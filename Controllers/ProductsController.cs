using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
//using Microsoft.Build.Tasks;
using Microsoft.EntityFrameworkCore;
using releng.Data;
using releng.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace releng.Controllers
{
    public class ProductsController : Controller
    {
        private readonly relengContext _context;

        public ProductsController(relengContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index(string productYear, string searchString)
        {
            if (_context.Product == null)
            {
                return Problem("Entity set 'relengContext.Product'  is null.");
            }

            // Use LINQ to get list of Years.
            IQueryable<string> genreQuery = from m in _context.Product
                                            orderby m.Year.ToString()
                                            select m.Year.ToString();
            var products = from m in _context.Product
                         select m;

            if (!String.IsNullOrEmpty(searchString))
            {
                products = products.Where(s => s.Nominal!.ToUpper().Contains(searchString.ToUpper()));
            }

            if (!string.IsNullOrEmpty(productYear))
            {
                products = products.Where(x => x.Year.ToString() == productYear);
            }

            var productYearVM = new ProductYearViewModel
            {
                Years = new SelectList(await genreQuery.Distinct().ToListAsync()),
                Products = await products.ToListAsync()
            };

            return View(productYearVM);
        }

        //// POST: Products/Edit/5
        //// To protect from overposting attacks, enable the specific properties you want to bind to.
        //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Index(int id, [Bind("Id,Article,Nominal,Year,Grade,Ruler,Description,CategoryId,ImgMain,ListImg,Price,PriceDiscount")] Product product)
        //{
        //    if (id != product.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(product);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!ProductExists(product.Id))
        //            {
        //                return NotFound();
        //            }
        //            else
        //            {
        //                throw;
        //            }
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(product);
        //}

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            Console.WriteLine("Details");
            foreach (var p in product.ListImg) {
                Console.WriteLine(p); // <--- последнее изменине
            }
            Console.WriteLine("Details");
            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Article,Nominal,Year,Grade,Ruler,Description,CategoryId,ImgMain,ListImg,Price,PriceDiscount")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product.FindAsync(id);
            
            if (product == null)
            {
                return NotFound();
            }

            //var ListImg = from m in _context.SecondaryImg
            //              where m.ProductId == id
            //              select m;
            //foreach (var img in ListImg)
            //{
            //    Console.WriteLine(img.Src);
            //}
            
            //foreach (var img in ListImg)
            //{
            //    product.ListImg.Add(img.Src);
            //}
            //Console.WriteLine("Edit");
            //foreach (var p in product.ListImg)
            //{
            //    Console.WriteLine(p); // <--- последнее изменине
            //}
            //Console.WriteLine("Edit");


            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Article,Nominal,Year,Grade,Ruler,Description,CategoryId,ImgMain,ListImg,Price,PriceDiscount")] Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var ListImg = from m in _context.SecondaryImg
                                  where m.ProductId == id
                                  select m;
                    foreach (var img in ListImg)
                    {
                        product.ListImg.Add(img.Src);
                    }

                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Product
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Product.FindAsync(id);
            if (product != null)
            {
                _context.Product.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        //public List<Product> productsList() {
        //    List<Product> _product = new List<Product>();
        //    var product = from m in _context.Product select m;
        //    foreach (var p in product)
        //    {
        //        _product.Add(p);
        //    }
        //    return _product;
        //}

        private bool ProductExists(int id)
        {
            return _context.Product.Any(e => e.Id == id);
        }
    }
}
