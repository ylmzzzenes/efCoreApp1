using efCoreApp1.Data;
using efCoreApp1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace efCoreApp1.Controllers
{
    public class KursKayitController : Controller
    {
        private readonly DataContext _context;

        public KursKayitController(DataContext context)
        {
            _context = context;
        }
        public async  Task<IActionResult> Index()
        {
            var kursKayitlari = await
                _context
                .KursKayitlari
                .Include(o => o.Ogrenci)
                .Include(k => k.Kurs)
                .ToListAsync();

            return View(kursKayitlari);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Ogrenciler = new SelectList(await _context.Ogrenciler.ToListAsync(),"OgrenciId","AdSoyad");
            ViewBag.Kurslar = new SelectList(await _context.Kurslar.ToListAsync(),"KursId","Baslik");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KursKayit model)
        {
            model.KayitTarihi = DateTime.Now;
            _context.KursKayitlari.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var kurskayit = await
                _context
                .KursKayitlari
                .Include(x => x.Ogrenci)
                .Include(x => x.Kurs)
                .FirstOrDefaultAsync(x => x.KayitId == id);
            if (kurskayit == null)
            {
                return NotFound();

            }
            ViewBag.Ogrenciler = new SelectList(await _context.Ogrenciler.ToListAsync(), "OgrenciId", "AdSoyad");
            ViewBag.Kurslar = new SelectList(await _context.Kurslar.ToListAsync(), "KursId", "Baslik");
            return View(kurskayit);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, KursKayitViewModel model)
        {
            if (id != model.KayitId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.KursKayitlari.Update(new KursKayit () { KayitId = model.KayitId, OgrenciId = model.OgrenciId, KursId = model.KursId});
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    if (!_context.KursKayitlari.Any(x => x.KayitId == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Index");
            }
            ViewBag.Ogrenciler = new SelectList(await _context.Ogrenciler.ToListAsync(), "OgrenciId", "AdSoyad");
            ViewBag.Kurslar = new SelectList(await _context.Kurslar.ToListAsync(), "KursId", "Baslik");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kurs = await 
                _context.KursKayitlari
                .Include(x => x.Ogrenci)
                .Include(x => x.Kurs)
                .FirstOrDefaultAsync( e => e.OgrenciId == id);

            if (kurs == null)
            {
                return NotFound();
            }
            return View(kurs);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromForm]int id)
        {
            var kurs = await
                _context.KursKayitlari
                .Include(x => x.Ogrenci)
                .Include(x => x.Kurs)
                .FirstOrDefaultAsync(e => e.OgrenciId == id);
            if (kurs == null)
            {
                return NotFound();
            }

            _context.Remove(kurs);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
