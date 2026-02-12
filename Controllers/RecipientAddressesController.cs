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
    public class RecipientAddressesController : Controller
    {
        private readonly relengContext _context;

        public RecipientAddressesController(relengContext context)
        {
            _context = context;
        }

        // GET: RecipientAddresses
        public async Task<IActionResult> Index()
        {
            return View(await _context.RecipientAddress.ToListAsync());
        }

        // GET: RecipientAddresses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipientAddress = await _context.RecipientAddress
                .FirstOrDefaultAsync(m => m.Id == id);
            if (recipientAddress == null)
            {
                return NotFound();
            }

            return View(recipientAddress);
        }

        // GET: RecipientAddresses/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RecipientAddresses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MailIndex,Address")] RecipientAddress recipientAddress)
        {
            if (ModelState.IsValid)
            {
                _context.Add(recipientAddress);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(recipientAddress);
        }

        // GET: RecipientAddresses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipientAddress = await _context.RecipientAddress.FindAsync(id);
            if (recipientAddress == null)
            {
                return NotFound();
            }
            return View(recipientAddress);
        }

        // POST: RecipientAddresses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MailIndex,Address")] RecipientAddress recipientAddress)
        {
            if (id != recipientAddress.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recipientAddress);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecipientAddressExists(recipientAddress.Id))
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
            return View(recipientAddress);
        }

        // GET: RecipientAddresses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recipientAddress = await _context.RecipientAddress
                .FirstOrDefaultAsync(m => m.Id == id);
            if (recipientAddress == null)
            {
                return NotFound();
            }

            return View(recipientAddress);
        }

        // POST: RecipientAddresses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recipientAddress = await _context.RecipientAddress.FindAsync(id);
            if (recipientAddress != null)
            {
                _context.RecipientAddress.Remove(recipientAddress);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RecipientAddressExists(int id)
        {
            return _context.RecipientAddress.Any(e => e.Id == id);
        }
    }
}
