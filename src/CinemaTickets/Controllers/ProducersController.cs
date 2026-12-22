using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers;

public class ProducersController(IProducersService service) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await service.GetAllAsync(cancellationToken));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var entity = await service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new ProducerFormModel());

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(ProducerFormModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(form);

        await service.AddAsync(ToEntity(form), cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var entity = await service.GetByIdAsync(id, cancellationToken);
        if (entity is null)
            return NotFound();

        ViewData["Id"] = id;
        return View(new ProducerFormModel { FullName = entity.FullName, ProfilePictureURL = entity.ProfilePictureURL, Bio = entity.Bio });
    }

    [HttpPost, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit([FromRoute] int id, ProducerFormModel form, CancellationToken cancellationToken)
    {
        ViewData["Id"] = id;
        if (!ModelState.IsValid)
            return View(form);

        if (!await service.UpdateAsync(id, ToEntity(form), cancellationToken))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var entity = await service.GetByIdAsync(id, cancellationToken);
        return entity is null ? NotFound() : View(entity);
    }

    [HttpPost, ActionName("Delete"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken cancellationToken)
    {
        if (!await service.DeleteAsync(id, cancellationToken))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }

    private static Producer ToEntity(ProducerFormModel form) => new() { FullName = form.FullName, ProfilePictureURL = form.ProfilePictureURL, Bio = form.Bio };
}
