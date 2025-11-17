using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DbUbz.Models;

namespace DbUbz.Controllers
{
    public class RollesController : Controller
    {
        private readonly PersonsDatabaseContext _context;

        public RollesController(PersonsDatabaseContext context)
        {
            _context = context;
        }

        // GET: Rolles
        public async Task<IActionResult> Index()
        {
            return View(await _context.Rolle.ToListAsync());
        }

        // GET: Rolles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rolle = await _context.Rolle
                .FirstOrDefaultAsync(m => m.RollPk == id);
            if (rolle == null)
            {
                return NotFound();
            }

            return View(rolle);
        }

        // GET: Rolles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Rolles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RollPk,RollTitel")] Rolle rolle)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rolle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(rolle);
        }

        // GET: Rolles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rolle = await _context.Rolle.FindAsync(id);
            if (rolle == null)
            {
                return NotFound();
            }
            return View(rolle);
        }

        // POST: Rolles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RollPk,RollTitel")] Rolle rolle)
        {
            if (id != rolle.RollPk)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rolle);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RolleExists(rolle.RollPk))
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
            return View(rolle);
        }

        // GET: Rolles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rolle = await _context.Rolle
                .FirstOrDefaultAsync(m => m.RollPk == id);
            if (rolle == null)
            {
                return NotFound();
            }

            return View(rolle);
        }

        // POST: Rolles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rolle = await _context.Rolle.FindAsync(id);
            if (rolle != null)
            {
                _context.Rolle.Remove(rolle);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RolleExists(int id)
        {
            return _context.Rolle.Any(e => e.RollPk == id);
        }
    }
}
