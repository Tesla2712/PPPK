using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PPPKProjekt1.Data;
using PPPKProjekt1.Models;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Threading.Tasks;

namespace PPPKProjekt1.Controllers
{
    public class PovijestbolestiController : Controller
    {
        private readonly IRepository<Povijestbolesti> _repository;
        private readonly AppDbContext _context;
        private readonly ILogger<PovijestbolestiController> _logger;

        public PovijestbolestiController(IRepository<Povijestbolesti> repository, ILogger<PovijestbolestiController> logger, AppDbContext context)
        {
            _repository = repository;
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var povijesti = await _context.Povijestbolestis
                .Include(p => p.Pacijent)
                .ToListAsync();
            return View(povijesti);
        }

        public async Task<IActionResult> Details(int id)
        {
            var povijest = await _repository.GetByIdAsync(id);
            if (povijest == null) return NotFound();
            return View(povijest);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Pacijenti = await _context.Pacijents
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Ime + " " + p.Prezime })
                .ToListAsync();
            return View(new Povijestbolesti());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Povijestbolesti povijest)
        {
            if (ModelState.IsValid)
            {
                await _repository.AddAsync(povijest);
                await _repository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await LoadPacijenti();
            return View(povijest);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var povijest = await _repository.GetByIdAsync(id);
            if (povijest == null) return NotFound();
            await LoadPacijenti();
            return View(povijest);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Povijestbolesti povijest)
        {
            if (id != povijest.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                _repository.Update(povijest);
                await _repository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await LoadPacijenti();
            return View(povijest);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var povijest = await _repository.GetByIdAsync(id);
            if (povijest == null) return NotFound();
            return View(povijest);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var povijest = await _repository.GetByIdAsync(id);
            if (povijest == null) return NotFound();

            _repository.Delete(povijest);
            await _repository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadPacijenti()
        {
            ViewBag.Pacijenti = await _context.Pacijents
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Ime + " " + p.Prezime })
                .ToListAsync();
        }
    }
}
