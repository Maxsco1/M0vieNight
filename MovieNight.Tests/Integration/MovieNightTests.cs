using Microsoft.EntityFrameworkCore;
using MovieNight.Application;
using MovieNight.Domain.Exceptions;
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

    [Test]
    public async Task CreateAsyncCreatesNewMovieNight()
    {
        var user = await _context.Users.FirstAsync();
        var movie = await _context.Movies.FirstAsync();
        var newMovieNight = new Domain.Models.MovieNight(Guid.NewGuid(), movie, "New Night", "New description", user, [], DateTime.Parse("2024-06-02T20:00:00Z"));

        var createdMovieNight = await _service.CreateAsync(newMovieNight);

        Assert.AreEqual(newMovieNight, createdMovieNight);
    }

    [Test]
    public async Task CreateAsyncThrowsOnExistingMovieNightId()
    {
        var existingMovieNight = await _context.MovieNights.FirstAsync();
        var newMovieNight = new Domain.Models.MovieNight(existingMovieNight.MovieNightId, existingMovieNight.MovieShown, "Another Night", "Another description", existingMovieNight.Host, [], DateTime.Parse("2024-06-02T20:00:00Z"));

        var exception = await Assert.ThrowsAsync<EntityAlreadyExistsException>(
            async () => await _service.CreateAsync(newMovieNight)
        );

        Assert.AreEqual($"A(n) MovieNight with id \"{existingMovieNight.MovieNightId}\" already exists.", exception.Message);
    }

    [Test]
    public async Task GetByIdAsyncReturnsExpectedMovieNightOnExistingId()
    {
        var existingMovieNight = await _context.MovieNights.FirstAsync();
        var movieNightFromDb = await _service.GetByIdAsync(existingMovieNight.MovieNightId);
        Assert.AreEqual(existingMovieNight, movieNightFromDb);
    }

    [Test]
    public async Task GetByIdAsyncThrowsOnNonExistentId()
    {
        var nonExistentId = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityDoesNotExistException>(
            async () => await _service.GetByIdAsync(nonExistentId)
        );

        Assert.AreEqual($"No MovieNight with MovieNightId \"{nonExistentId}\" exists.", exception.Message);
    }

    [Test]
    public async Task GetAllAsyncReturnsAllMovieNights()
    {
        var movieNightsFromDb = await _service.GetAllAsync();
        var movieNightsInContext = await _context.MovieNights.ToListAsync();

        Assert.That(movieNightsFromDb, Is.EquivalentTo(movieNightsInContext));
    }

    [Test]
    public async Task GetAllAsyncReturnsEmptyListIfNoMovieNights()
    {
        _context.MovieNights.RemoveRange(_context.MovieNights);
        await _context.SaveChangesAsync();

        var movieNightsFromDb = await _service.GetAllAsync();

        Assert.IsEmpty(movieNightsFromDb);
    }

    [Test]
    public async Task GetAllByUserIdAsyncReturnsAllMovieNightsForUser()
    {
        var user = await _context.Users.FirstAsync();
        var movieNightsFromDb = await _service.GetAllByUserIdAsync(user.Id);
        var movieNightsInContext = await _context.MovieNights.Where(mn => mn.Host.Id == user.Id).ToListAsync();

        Assert.That(movieNightsFromDb, Is.EquivalentTo(movieNightsInContext));
    }

    [Test]
    public async Task DeleteByIdAsyncDeletesExpectedMovieNight()
    {
        var movieNight = await _context.MovieNights.FirstAsync();
        await _service.DeleteByIdAsync(movieNight.MovieNightId);

        Assert.False(await _service.ExistsByIdAsync(movieNight.MovieNightId));
    }

    [Test]
    public async Task DeleteByIdAsyncThrowsOnNonExistentId()
    {
        var nonExistentId = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityDoesNotExistException>(
            async () => await _service.DeleteByIdAsync(nonExistentId)
        );

        Assert.AreEqual($"No MovieNight with MovieNightId \"{nonExistentId}\" exists.", exception.Message);
    }

    [Test]
    public async Task UpdateAsyncUpdatesExpectedMovieNight()
    {
        var newMovie = new Movie(0, "Updated Movie", "A movie about updates", [], "Horror", [], DateOnly.FromDateTime(DateTime.Parse("2024-06-03T20:00:00Z")), "update.png");
        var movieNight = await _context.MovieNights.FirstAsync();
        var newMovieNight = new Domain.Models.MovieNight(movieNight.MovieNightId, newMovie, "Updated Title", "Updated Description", _context.Users.First(), [], DateTime.Parse("2024-06-03T20:00:00Z"));

        await _service.UpdateAsync(newMovieNight);

        Assert.AreEqual(newMovieNight, await _service.GetByIdAsync(newMovieNight.MovieNightId));
    }

    [Test]
    public async Task UpdateAsyncThrowsOnNonExistentId()
    {
        var nonExistentId = Guid.NewGuid();
        var newMovie = new Movie(0, "Updated Movie", "A movie about updates", [], "Horror", [], DateOnly.FromDateTime(DateTime.Parse("2024-06-03T20:00:00Z")), "update.png");
        var newMovieNight = new Domain.Models.MovieNight(nonExistentId, newMovie, "Updated Title", "Updated Description", _context.Users.First(), [], DateTime.Parse("2024-06-03T20:00:00Z"));

        var exception = await Assert.ThrowsAsync<EntityDoesNotExistException>(
            async () => await _service.UpdateAsync(newMovieNight)
        );

        Assert.AreEqual($"No MovieNight with MovieNightId \"{nonExistentId}\" exists.", exception.Message);
    }
}