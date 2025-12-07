using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CeraKurumsal.Models;

namespace CeraKurumsal.Controllers
{
    public class PersonellerController : Controller
    {
        private readonly CeraKalipProContext _context;

        public PersonellerController(CeraKalipProContext context)
        {
            _context = context;
        }

        // GET: Personeller
        public async Task<IActionResult> Index()
        {
            var ceraKalipProContext = _context.Personellers.Include(p => p.Departman);
            return View(await ceraKalipProContext.ToListAsync());
        }

        // GET: Personeller/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personeller = await _context.Personellers
                .Include(p => p.Departman)
                .FirstOrDefaultAsync(m => m.PersonelId == id);
            if (personeller == null)
            {
                return NotFound();
            }

            return View(personeller);
        }

        // GET: Personeller/Create
        public IActionResult Create()
        {
            ViewData["DepartmanId"] = new SelectList(_context.Departmanlars, "DepartmanId", "DepartmanId");
            return View();
        }

        // POST: Personeller/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PersonelId,AdSoyad,KullaniciAdi,Sifre,DepartmanId,Rol,AktifMi")] Personeller personeller)
        {
            if (ModelState.IsValid)
            {
                _context.Add(personeller);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmanId"] = new SelectList(_context.Departmanlars, "DepartmanId", "DepartmanId", personeller.DepartmanId);
            return View(personeller);
        }

        // GET: Personeller/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personeller = await _context.Personellers.FindAsync(id);
            if (personeller == null)
            {
                return NotFound();
            }
            ViewData["DepartmanId"] = new SelectList(_context.Departmanlars, "DepartmanId", "DepartmanId", personeller.DepartmanId);
            return View(personeller);
        }

        // POST: Personeller/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PersonelId,AdSoyad,KullaniciAdi,Sifre,DepartmanId,Rol,AktifMi")] Personeller personeller)
        {
            if (id != personeller.PersonelId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(personeller);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PersonellerExists(personeller.PersonelId))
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
            ViewData["DepartmanId"] = new SelectList(_context.Departmanlars, "DepartmanId", "DepartmanId", personeller.DepartmanId);
            return View(personeller);
        }

        // GET: Personeller/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personeller = await _context.Personellers
                .Include(p => p.Departman)
                .FirstOrDefaultAsync(m => m.PersonelId == id);
            if (personeller == null)
            {
                return NotFound();
            }

            return View(personeller);
        }

        // POST: Personeller/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var personeller = await _context.Personellers.FindAsync(id);
            if (personeller != null)
            {
                _context.Personellers.Remove(personeller);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PersonellerExists(int id)
        {
            return _context.Personellers.Any(e => e.PersonelId == id);
        }
    }
}
