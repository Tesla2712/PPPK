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
    public class PregledController : Controller
    {
        private readonly IRepository<Pregled> _repository;
        private readonly AppDbContext _context;
        private readonly ILogger<PregledController> _logger;

        public PregledController(IRepository<Pregled> repository, ILogger<PregledController> logger, AppDbContext context)
        {
            _repository = repository;
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pregledi = await _context.Pregleds
                .Include(p => p.Pacijent)
                .Include(p => p.Tippregleda)
                .ToListAsync();

            return View(pregledi);
        }

        public async Task<IActionResult> Details(int id)
        {
            var pregled = await _context.Pregleds
                .Include(p => p.Pacijent)
                .Include(p => p.Tippregleda)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pregled == null) return NotFound();
            return View(pregled);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Pacijenti = await _context.Pacijents
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Ime + " " + p.Prezime })
                .ToListAsync();

            ViewBag.TipoviPregleda = await _context.Tippregleda
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = $"{t.Kod} - {t.Naziv}" })
                .ToListAsync();

            return View(new Pregled { Datumvrijeme = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pregled pregled)
        {
            _logger.LogInformation("Received Pregled: Pacijentid={Pacijentid}, Tippregledaid={Tippregledaid}, Datumvrijeme={Datumvrijeme}, Napomena={Napomena}",
                pregled.Pacijentid, pregled.Tippregledaid, pregled.Datumvrijeme, pregled.Napomena);

            foreach (var key in ModelState.Keys)
            {
                foreach (var error in ModelState[key].Errors)
                {
                    _logger.LogWarning($"Validation Error: Field '{key}' - {error.ErrorMessage}");
                }
            }

            if (ModelState.IsValid)
            {
                await _repository.AddAsync(pregled);
                await _repository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await LoadDropdowns();
            return View(pregled);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var pregled = await _repository.GetByIdAsync(id);
            if (pregled == null) return NotFound();

            await LoadDropdowns();
            return View(pregled);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pregled pregled)
        {
            if (id != pregled.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                _repository.Update(pregled);
                await _repository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadDropdowns();
            return View(pregled);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var pregled = await _repository.GetByIdAsync(id);
            if (pregled == null) return NotFound();
            return View(pregled);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pregled = await _repository.GetByIdAsync(id);
            if (pregled == null) return NotFound();

            _repository.Delete(pregled);
            await _repository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropdowns()
        {
            ViewBag.Pacijenti = await _context.Pacijents
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Ime + " " + p.Prezime })
                .ToListAsync();

            ViewBag.TipoviPregleda = await _context.Tippregleda
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = $"{t.Kod} - {t.Naziv}" })
                .ToListAsync();
        }
    }
}
