using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PPPKProjekt1.Data;
using PPPKProjekt1.Models;

namespace PPPKProjekt1.Controllers
{
    public class DokumentController : Controller
    {
        private readonly IRepository<Dokument> _repository;
        private readonly AppDbContext _context;
        private readonly ILogger<DokumentController> _logger;

        public DokumentController(IRepository<Dokument> repository, AppDbContext context, ILogger<DokumentController> logger)
        {
            _repository = repository;
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var dokumenti = await _context.Dokuments
                .Include(d => d.Pregled)
                    .ThenInclude(p => p.Pacijent)
                .ToListAsync();
            return View(dokumenti);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dokument = await _context.Dokuments
                .Include(d => d.Pregled)
                    .ThenInclude(p => p.Pacijent)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (dokument == null) return NotFound();
            return View(dokument);
        }

        public IActionResult Create()
        {
            PreparePregledDropdown();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormFile file, Dokument dokument)
        {
            _logger.LogInformation("Create POST called");
            _logger.LogInformation($"File received: {(file != null ? file.FileName : "null")}");

            if (file != null && file.Length > 0)
            {
                var fileName = Path.GetFileName(file.FileName);
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                if (!Directory.Exists(uploadPath))
                {
                    _logger.LogInformation($"Uploads directory not found, creating: {uploadPath}");
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await file.CopyToAsync(stream);

                dokument.Putanja = "/uploads/" + fileName;
                dokument.Vrsta = file.ContentType;
                dokument.Velicina = (int)file.Length;
                dokument.Datumdodavanja = DateTime.Now;

                _logger.LogInformation($"File saved: {dokument.Putanja}");
            }
            else
            {
                _logger.LogWarning("No file received or empty file.");
                ModelState.AddModelError("Putanja", "Potrebno je odabrati datoteku.");
            }

            if (ModelState.IsValid)
            {
                await _repository.AddAsync(dokument);
                await _repository.SaveChangesAsync();
                _logger.LogInformation("Dokument uspješno spremljen.");
                return RedirectToAction(nameof(Index));
            }
            else
            {
                _logger.LogWarning("Model state invalid.");
                foreach (var key in ModelState.Keys)
                {
                    foreach (var error in ModelState[key].Errors)
                    {
                        _logger.LogWarning($"Validation error on {key}: {error.ErrorMessage}");
                    }
                }
            }

            PreparePregledDropdown();
            return View(dokument);
        }


        public async Task<IActionResult> Edit(int id)
        {
            var dokument = await _repository.GetByIdAsync(id);
            if (dokument == null) return NotFound();

            PreparePregledDropdown();
            return View(dokument);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Dokument dokument)
        {
            if (id != dokument.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                _repository.Update(dokument);
                await _repository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(dokument);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var dokument = await _repository.GetByIdAsync(id);
            if (dokument == null) return NotFound();
            return View(dokument);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dokument = await _repository.GetByIdAsync(id);
            if (dokument == null) return NotFound();
            _repository.Delete(dokument);
            await _repository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private void PreparePregledDropdown()
        {
            ViewBag.PreglediList = _context.Pregleds
                .Include(p => p.Pacijent)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = $"{p.Pacijent.Ime} {p.Pacijent.Prezime} - {p.Datumvrijeme:g}"
                })
                .ToList();
        }
    }
}
