using cinemaTickets.Data.Enums;
using cinemaTickets.ViewModels;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace CinemaTickets.Tests;

public class ValidationTests
{
    [Fact]
    public void Movie_WithEndDateBeforeStartDate_IsInvalid()
    {
        var model = new MovieFormModel
        {
            Name = "Movie", Description = "Description", Price = 12.50m, ImageURL = "/images/placeholder.png",
            CinemaId = 1, ProducerId = 1, MovieCategory = MovieCategory.Action,
            StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(-1)
        };

        var errors = new List<ValidationResult>();
        Assert.False(Validator.TryValidateObject(model, new ValidationContext(model), errors, true));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(model.EndDate)));
    }
}
