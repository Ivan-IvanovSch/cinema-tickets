using cinemaTickets.Controllers;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CinemaTickets.Tests;

public class ControllerTests
{
    [Fact]
    public async Task Details_WithMissingActor_ReturnsNotFound()
    {
        var service = new Mock<IActorsService>();
        service.Setup(s => s.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Actor?)null);
        var controller = new ActorsController(service.Object);

        Assert.IsType<NotFoundResult>(await controller.Details(999, CancellationToken.None));
    }

    [Fact]
    public async Task Create_InvalidModelState_RendersOriginalModelAndDoesNotSave()
    {
        var service = new Mock<IActorsService>();
        var controller = new ActorsController(service.Object);
        var form = new ActorFormModel();
        controller.ModelState.AddModelError(nameof(form.FullName), "Full name is required.");

        var result = Assert.IsType<ViewResult>(await controller.Create(form, CancellationToken.None));
        Assert.Same(form, result.Model);
        service.Verify(s => s.AddAsync(It.IsAny<Actor>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task MovieDetails_WithMissingMovie_ReturnsNotFound()
    {
        var service = new Mock<IMoviesService>();
        service.Setup(s => s.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Movie?)null);
        var controller = new MoviesController(service.Object, Mock.Of<ICinemasService>(),
            Mock.Of<IProducersService>(), Mock.Of<IActorsService>());

        Assert.IsType<NotFoundResult>(await controller.Details(999, CancellationToken.None));
    }
}
