using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace cinemaTickets.Controllers;

public class MoviesController(IMoviesService service, ICinemasService cinemas,
    IProducersService producers, IActorsService actors) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
        => View(await service.GetAllAsync(cancellationToken));

    public async Task<IActionResult> Filter(string? searchString, CancellationToken cancellationToken)
        => View("Index", await service.FilterAsync(searchString ?? string.Empty, cancellationToken));

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        return movie is null ? NotFound() : View(movie);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var form = new MovieFormModel { StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1) };
        await PopulateListsAsync(cancellationToken);
        return View(form);
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(MovieFormModel form, CancellationToken cancellationToken)
    {
        await ValidateRelationshipsAsync(form, cancellationToken);
        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(cancellationToken);
            return View(form);
        }

        await service.AddAsync(ToMovie(form), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        if (movie is null)
            return NotFound();

        ViewData["Id"] = id;
        await PopulateListsAsync(cancellationToken);
        return View(new MovieFormModel
        {
            Name = movie.Name ?? string.Empty, Description = movie.Description ?? string.Empty,
            Price = movie.Price, ImageURL = movie.ImageURL ?? string.Empty,
            StartDate = movie.StartDate, EndDate = movie.EndDate, MovieCategory = movie.MovieCategory,
            CinemaId = movie.CinemaId, ProducerId = movie.ProducerId,
            ActorIds = movie.Actors_Movies.Select(am => am.ActorId).ToList()
        });
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit([FromRoute] int id, MovieFormModel form, CancellationToken cancellationToken)
    {
        ViewData["Id"] = id;
        await ValidateRelationshipsAsync(form, cancellationToken);
        if (!ModelState.IsValid)
        {
            await PopulateListsAsync(cancellationToken);
            return View(form);
        }

        if (!await service.UpdateAsync(id, ToMovie(form), cancellationToken))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var movie = await service.GetByIdAsync(id, cancellationToken);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken cancellationToken)
    {
        if (!await service.DeleteAsync(id, cancellationToken))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateListsAsync(CancellationToken cancellationToken)
    {
        ViewBag.Cinemas = new SelectList(await cinemas.GetAllAsync(cancellationToken), "Id", "Name");
        ViewBag.Producers = new SelectList(await producers.GetAllAsync(cancellationToken), "Id", "FullName");
        ViewBag.Actors = new MultiSelectList(await actors.GetAllAsync(cancellationToken), "Id", "FullName");
    }

    private async Task ValidateRelationshipsAsync(MovieFormModel form, CancellationToken cancellationToken)
    {
        if (await cinemas.GetByIdAsync(form.CinemaId, cancellationToken) is null)
            ModelState.AddModelError(nameof(form.CinemaId), "Select an existing cinema.");
        if (await producers.GetByIdAsync(form.ProducerId, cancellationToken) is null)
            ModelState.AddModelError(nameof(form.ProducerId), "Select an existing producer.");

        var validIds = (await actors.GetAllAsync(cancellationToken)).Select(a => a.Id).ToHashSet();
        if (form.ActorIds.Any(id => !validIds.Contains(id)))
            ModelState.AddModelError(nameof(form.ActorIds), "Select existing actors.");
    }

    private static Movie ToMovie(MovieFormModel form) => new()
    {
        Name = form.Name,
        Description = form.Description,
        Price = form.Price,
        ImageURL = form.ImageURL,
        StartDate = form.StartDate.GetValueOrDefault(),
        EndDate = form.EndDate.GetValueOrDefault(),
        MovieCategory = form.MovieCategory.GetValueOrDefault(),
        CinemaId = form.CinemaId,
        ProducerId = form.ProducerId,
        Actors_Movies = form.ActorIds.Distinct().Select(id => new Actor_Movie { ActorId = id }).ToList()
    };
}
