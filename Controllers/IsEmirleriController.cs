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
    public class IsEmirleriController : Controller
    {
        private readonly CeraKalipProContext _context;

        public IsEmirleriController(CeraKalipProContext context)
        {
            _context = context;
        }

        // GET: IsEmirleri
        public async Task<IActionResult> Index()
        {
            var ceraKalipProContext = _context.IsEmirleris.Include(i => i.OlusturanPersonel);
            return View(await ceraKalipProContext.ToListAsync());
        }

        // GET: IsEmirleri/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var isEmirleri = await _context.IsEmirleris
                .Include(i => i.OlusturanPersonel)
                .FirstOrDefaultAsync(m => m.IsId == id);
            if (isEmirleri == null)
            {
                return NotFound();
            }

            return View(isEmirleri);
        }

        // GET: IsEmirleri/Create
        public IActionResult Create()
        {
            ViewData["OlusturanPersonelId"] = new SelectList(_context.Personellers, "PersonelId", "PersonelId");
            return View();
        }

        // POST: IsEmirleri/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IsId,ProjeKodu,MusteriAdi,IsAdi,Aciklama,Oncelik,Durum,BaslangicTarihi,PlanlananBitisTarihi,OlusturanPersonelId")] IsEmirleri isEmirleri)
        {
            if (ModelState.IsValid)
            {
                _context.Add(isEmirleri);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["OlusturanPersonelId"] = new SelectList(_context.Personellers, "PersonelId", "PersonelId", isEmirleri.OlusturanPersonelId);
            return View(isEmirleri);
        }

        // GET: IsEmirleri/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var isEmirleri = await _context.IsEmirleris.FindAsync(id);
            if (isEmirleri == null)
            {
                return NotFound();
            }
            ViewData["OlusturanPersonelId"] = new SelectList(_context.Personellers, "PersonelId", "PersonelId", isEmirleri.OlusturanPersonelId);
            return View(isEmirleri);
        }

        // POST: IsEmirleri/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IsId,ProjeKodu,MusteriAdi,IsAdi,Aciklama,Oncelik,Durum,BaslangicTarihi,PlanlananBitisTarihi,OlusturanPersonelId")] IsEmirleri isEmirleri)
        {
            if (id != isEmirleri.IsId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(isEmirleri);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IsEmirleriExists(isEmirleri.IsId))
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
            ViewData["OlusturanPersonelId"] = new SelectList(_context.Personellers, "PersonelId", "PersonelId", isEmirleri.OlusturanPersonelId);
            return View(isEmirleri);
        }

        // GET: IsEmirleri/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var isEmirleri = await _context.IsEmirleris
                .Include(i => i.OlusturanPersonel)
                .FirstOrDefaultAsync(m => m.IsId == id);
            if (isEmirleri == null)
            {
                return NotFound();
            }

            return View(isEmirleri);
        }

        // POST: IsEmirleri/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var isEmirleri = await _context.IsEmirleris.FindAsync(id);
            if (isEmirleri != null)
            {
                _context.IsEmirleris.Remove(isEmirleri);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IsEmirleriExists(int id)
        {
            return _context.IsEmirleris.Any(e => e.IsId == id);
        }
    }
}
