using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PPPKProjekt1.Data;
using PPPKProjekt1.Models;

namespace PPPKProjekt1.Controllers
{
    public class ReceptController : Controller
    {
        private readonly IRepository<Recept> _repository;
        private readonly AppDbContext _context;

        public ReceptController(IRepository<Recept> repository, AppDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var recepti = await _context.Recepts
                .Include(r => r.Pacijent)
                .ToListAsync();
            return View(recepti);
        }

        public async Task<IActionResult> Details(int id)
        {
            var recept = await _context.Recepts
                .Include(r => r.Pacijent)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (recept == null) return NotFound();
            return View(recept);
        }

        public IActionResult Create()
        {
            ViewBag.Pacijenti = _context.Pacijents
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.Ime} {p.Prezime}"
                }).ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Recept recept)
        {
            if (ModelState.IsValid)
            {
                await _repository.AddAsync(recept);
                await _repository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(recept);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var recept = await _repository.GetByIdAsync(id);
            if (recept == null) return NotFound();

            ViewBag.PacijentiList = _context.Pacijents
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Ime + " " + p.Prezime
                }).ToList();

            return View(recept);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Recept recept)
        {
            if (id != recept.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                _repository.Update(recept);
                await _repository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.PacijentiList = _context.Pacijents
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Ime + " " + p.Prezime
                }).ToList();

            return View(recept);
        }


        public async Task<IActionResult> Delete(int id)
        {
            var recept = await _context.Recepts
                .Include(r => r.Pacijent)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (recept == null) return NotFound();
            return View(recept);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recept = await _repository.GetByIdAsync(id);
            if (recept == null) return NotFound();
            _repository.Delete(recept);
            await _repository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
