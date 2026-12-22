using cinemaTickets.Data;
using cinemaTickets.Data.Enums;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CinemaTickets.Tests;

public class ServiceTests
{
    [Fact]
    public async Task DeleteProducer_WithSameActorId_LeavesActorIntact()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Actors.Add(new Actor { Id = 42, FullName = "Test actor", Bio = "Actor", ProfilePictureURL = "/images/placeholder.png" });
        db.Producers.Add(new Producer { Id = 42, FullName = "Test producer", Bio = "Producer", ProfilePictureURL = "/images/placeholder.png" });
        await db.SaveChangesAsync();

        var service = new ProducersService(db, NullLogger<ProducersService>.Instance);
        Assert.True(await service.DeleteAsync(42));
        Assert.False(await db.Producers.AnyAsync(p => p.Id == 42));
        Assert.True(await db.Actors.AnyAsync(a => a.Id == 42));
    }

    [Fact]
    public async Task Movies_FilterMatchesPartialTitleAndDescription_AndDetailsLoadRelations()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var cinema = new Cinema { Name = "Cinema", Description = "Cinema", Logo = "/images/placeholder.png" };
        var producer = new Producer { FullName = "Producer", Bio = "Bio", ProfilePictureURL = "/images/placeholder.png" };
        var actor = new Actor { FullName = "Actor", Bio = "Bio", ProfilePictureURL = "/images/placeholder.png" };
        var movie = new Movie
        {
            Name = "The Great Adventure", Description = "A mountain story", Cinema = cinema, Producer = producer,
            Price = 12.50m, ImageURL = "/images/placeholder.png", MovieCategory = MovieCategory.Action,
            StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1),
            Actors_Movies = [new Actor_Movie { Actor = actor }]
        };
        db.Movies.Add(movie);
        db.Movies.Add(new Movie
        {
            Name = "Other film", Description = "Another story", Cinema = cinema, Producer = producer,
            Price = 5m, MovieCategory = MovieCategory.Comedy,
            StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1)
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var service = new MoviesService(db, NullLogger<MoviesService>.Instance);
        Assert.Equal(movie.Id, Assert.Single(await service.FilterAsync("Adventure")).Id);
        Assert.Equal(movie.Id, Assert.Single(await service.FilterAsync("mountain")).Id);
        Assert.Empty(await service.FilterAsync("nonexistent"));

        var details = await service.GetByIdAsync(movie.Id);
        Assert.NotNull(details);
        Assert.Equal("Cinema", details.Cinema?.Name);
        Assert.Equal("Producer", details.Producer?.FullName);
        Assert.Equal("Actor", Assert.Single(details.Actors_Movies).Actor?.FullName);
        Assert.Null(await service.GetByIdAsync(int.MaxValue));
    }

    [Fact]
    public async Task Actor_UpdateUsesRouteId_NotPostedId()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();

        db.Actors.AddRange(
            new Actor { Id = 1, FullName = "First", Bio = "Bio", ProfilePictureURL = "image" },
            new Actor { Id = 2, FullName = "Second", Bio = "Bio", ProfilePictureURL = "image" });
        await db.SaveChangesAsync();

        var service = new ActorsService(db, NullLogger<ActorsService>.Instance);
        Assert.True(await service.UpdateAsync(1, new Actor { Id = 2, FullName = "Updated", Bio = "Bio", ProfilePictureURL = "image" }));
        Assert.Equal("Updated", (await service.GetByIdAsync(1))?.FullName);
        Assert.Equal("Second", (await service.GetByIdAsync(2))?.FullName);
        Assert.False(await service.UpdateAsync(999, new Actor()));
    }
}
