using Microsoft.AspNetCore.Mvc;
using PPPKProjekt1.Models;

namespace PPPKProjekt1.Controllers
{
    public class PacijentController : Controller
    {
        private readonly IRepository<Pacijent> _repository;

        public PacijentController(IRepository<Pacijent> repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var pacijenti = await _repository.GetAllAsync();
            return View(pacijenti);
        }

        public async Task<IActionResult> Details(int id)
        {
            var pacijent = await _repository.GetByIdAsync(id);
            if (pacijent == null)
                return NotFound();
            return View(pacijent);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pacijent pacijent)
        {
            if (ModelState.IsValid)
            {
                await _repository.AddAsync(pacijent);
                await _repository.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(pacijent);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var pacijent = await _repository.GetByIdAsync(id);
            if (pacijent == null)
                return NotFound();
            return View(pacijent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pacijent pacijent)
        {
            if (id != pacijent.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    _repository.Update(pacijent);
                    await _repository.SaveChangesAsync();
                }
                catch
                {
                    return BadRequest();
                }
                return RedirectToAction(nameof(Index));
            }
            return View(pacijent);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var pacijent = await _repository.GetByIdAsync(id);
            if (pacijent == null)
                return NotFound();
            return View(pacijent);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pacijent = await _repository.GetByIdAsync(id);
            if (pacijent == null)
                return NotFound();

            _repository.Delete(pacijent);
            await _repository.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }

}
