using Microsoft.EntityFrameworkCore;
using MovieNight.Application;
using MovieNight.Domain.Models;
using MovieNight.Infrastructure;
using NUnit.Framework;

namespace MovieNight.Tests.Integration;

public class MovieNightTests
{
    private MovieNightDbContext _context = null!;
    private MovieNightService _service = null!;

    [SetUp]
    public async Task Setup()
    {
        var factory = new MovieNightDbContextFactory();
        _context = factory.CreateContext();
        _service = new(_context);
        var user = new User(Guid.NewGuid(), "harri40", "abcde", "Harry Jones", "harry.jones@example.com");
        var movie = new Movie(0, "example1", "desc1", [], "Horror", [], DateOnly.FromDayNumber(729635), "example.png");
        var movieNight = new Domain.Models.MovieNight(Guid.NewGuid(), movie, "Horror Night!", "A night of horror movies.", user, [], DateTime.Parse("2024-06-01T20:00:00Z"));
        _context.Users.Add(user);
        _context.Movies.Add(movie);
        _context.MovieNights.Add(movieNight);
        await _context.SaveChangesAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.Database.EnsureDeletedAsync();
        await _context.DisposeAsync();
    }

    [Test]
    public async Task ExistsByIdReturnsTrueOnExistingMovieNight()
    {
        var movieNight = await _context.MovieNights.FirstAsync();
        Assert.True(await _service.ExistsByIdAsync(movieNight.MovieNightId));
    }

    [Test]
    public async Task ExistsByIdReturnsFalseOnNonExistentMovieNight()
    {
        Assert.False(await _service.ExistsByIdAsync(Guid.NewGuid()));
    }
}