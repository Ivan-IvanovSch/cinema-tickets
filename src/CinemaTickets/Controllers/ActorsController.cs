using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Controllers
{
    public class ActorsController : Controller
    {
        private readonly IActorsService _service;
        public ActorsController(IActorsService service)
        {
            _service = service;
        }
        public async Task <IActionResult> Index()
        {
            var allActors = await _service.GetAll();
            return View(allActors);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create([Bind("FullName,ProfilePictureURL,Bio")] Actor actor)
        {
            if (!ModelState.IsValid)
            {
                return View(actor);
            }
            _service.Add(actor);
            return RedirectToAction("Index");
        }
        public async Task <IActionResult> Details(int id)
        {
            var actorDetails=await _service.GetById(id);
            if (actorDetails == null) { return View("NotFound"); }
            return View(actorDetails);
        }
        public async Task<IActionResult>Edit (int id)
        {
            var actorDetails = await _service.GetById(id);
            if (actorDetails == null) { return View("NotFound"); }
            return View(actorDetails);
        }
        
        [HttpPost]
        public IActionResult Edit(int id,[Bind("Id,FullName,ProfilePictureURL,Bio")] Actor actor)
        {
            if (!ModelState.IsValid)
            {
                return View(actor);
            }
            _service.Update(id,actor);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var actorDetails = await _service.GetById(id);
            if (actorDetails == null) { return View("NotFound"); }
            return View(actorDetails);
        }
        [HttpPost,ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
        
            await _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
