using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace cinemaTickets.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMoviesService _service;

        public MoviesController(IMoviesService db)
        {
            _service = db;
        }

        public async Task<IActionResult> Index()
        {
            var allMovies = await _service.GetAll();
            return View(allMovies);
        }

        public async Task<IActionResult> Filter(string searchString)
        {
            if (string.IsNullOrWhiteSpace(searchString))
                return RedirectToAction("Index");

            var filteredMovies = await _service.Filter(searchString.Trim());

            return View("Index", filteredMovies);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var movieDetail = await _service.GetById(id);

            if (movieDetail is not null)
                return View(movieDetail);

            return View("Index");
        }
    }
}