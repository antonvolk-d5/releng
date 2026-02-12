using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using releng.Data;
using releng.Models;

namespace releng.Controllers
{
    public class SecondaryImgsController : Controller
    {
        private readonly relengContext _context;

        public SecondaryImgsController(relengContext context)
        {
            _context = context;
        }

        // GET: SecondaryImgs
        public async Task<IActionResult> Index()
        {
            return View(await _context.SecondaryImg.ToListAsync());
        }

        // GET: SecondaryImgs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var secondaryImg = await _context.SecondaryImg
                .FirstOrDefaultAsync(m => m.Id == id);
            if (secondaryImg == null)
            {
                return NotFound();
            }

            return View(secondaryImg);
        }

        // GET: SecondaryImgs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SecondaryImgs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Src,ProductId")] SecondaryImg secondaryImg)
        {
            if (ModelState.IsValid)
            {
                _context.Add(secondaryImg);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(secondaryImg);
        }

        // GET: SecondaryImgs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var secondaryImg = await _context.SecondaryImg.FindAsync(id);
            if (secondaryImg == null)
            {
                return NotFound();
            }
            return View(secondaryImg);
        }

        // POST: SecondaryImgs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Src,ProductId")] SecondaryImg secondaryImg)
        {
            if (id != secondaryImg.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(secondaryImg);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SecondaryImgExists(secondaryImg.Id))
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
            return View(secondaryImg);
        }

        // GET: SecondaryImgs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var secondaryImg = await _context.SecondaryImg
                .FirstOrDefaultAsync(m => m.Id == id);
            if (secondaryImg == null)
            {
                return NotFound();
            }

            return View(secondaryImg);
        }

        // POST: SecondaryImgs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var secondaryImg = await _context.SecondaryImg.FindAsync(id);
            if (secondaryImg != null)
            {
                _context.SecondaryImg.Remove(secondaryImg);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SecondaryImgExists(int id)
        {
            return _context.SecondaryImg.Any(e => e.Id == id);
        }
    }
}
