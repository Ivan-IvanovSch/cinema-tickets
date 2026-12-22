using cinemaTickets.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using Xunit;

namespace CinemaTickets.Tests;

public class IntegrationTests
{
    [Fact]
    public async Task MoviesIndex_RendersSuccessfully_AndUnknownMovieReturns404()
    {
        await using var factory = new TestFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await db.Database.EnsureCreatedAsync();
            await DatabaseSeeder.SeedAsync(db);
        }

        using var response = await client.GetAsync("/Movies");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("The Shawshank Redemption", await response.Content.ReadAsStringAsync());

        using var missing = await client.GetAsync("/Movies/Details/99999");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var restricted = await client.GetAsync("/Movies/Create");
        Assert.Equal(HttpStatusCode.Redirect, restricted.StatusCode);
        Assert.Contains("/Account/Login", restricted.Headers.Location?.OriginalString ?? string.Empty);

        using var forgedPost = await client.PostAsync("/Account/Login",
            new FormUrlEncodedContent(new Dictionary<string, string> { ["UserName"] = "admin", ["Password"] = "fake" }));
        Assert.Equal(HttpStatusCode.BadRequest, forgedPost.StatusCode);
    }

    private sealed class TestFactory : WebApplicationFactory<Program>
    {
        private readonly SqliteConnection connection = new("Data Source=:memory:");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            // Resolve the nested src project even when using a .slnx solution.
            DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "CinemaTickets.slnx")))
                directory = directory.Parent;
            if (directory is not null)
                builder.UseContentRoot(Path.Combine(directory.FullName, "src", "CinemaTickets"));
            connection.Open();
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.RemoveAll<ApplicationDbContext>();
                services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connection));
            });
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
