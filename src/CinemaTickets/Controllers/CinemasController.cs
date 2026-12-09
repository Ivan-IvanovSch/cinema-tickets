using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Controllers
{
    public class CinemasController : Controller
    {
        private readonly ICinemasService _service;
        public CinemasController(ICinemasService db)
        {
            _service = db;
        }
        public async Task<IActionResult> Index()
        {
            var allCinemas = await _service.GetAll();
            return View(allCinemas);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create([Bind("Logo,Name,Description")] Cinema cinema)
        {
            if (!ModelState.IsValid)
            {
                return View(cinema);
            }
            _service.Add(cinema);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Details(int id)
        {
            var cinemaDetails = await _service.GetById(id);
            if (cinemaDetails == null) { return View("NotFound"); }
            return View(cinemaDetails);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var cinemaDetails = await _service.GetById(id);
            if (cinemaDetails == null) { return View("NotFound"); }
            return View(cinemaDetails);
        }

        [HttpPost]
        public IActionResult Edit(int id, [Bind("Id,Logo,Name,Description")] Cinema cinema)
        {
            if (!ModelState.IsValid)
            {
                return View(cinema);
            }
            _service.Update(id, cinema);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var cinemaDetails = await _service.GetById(id);
            if (cinemaDetails == null) { return View("NotFound"); }
            return View(cinemaDetails);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {

            await _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
