using MovieNight.Application;
using MovieNight.Domain.Exceptions;
using MovieNight.Domain.Models;
using MovieNight.Infrastructure;
using NUnit.Framework;

namespace MovieNight.Tests.Integration;

public class UserTests
{
    private MovieNightDbContext _context = null!;
    private UserService _service = null!;
    private Guid harryId = Guid.NewGuid();

    [SetUp]
    public async Task Setup()
    {
        var factory = new MovieNightDbContextFactory();
        _context = factory.CreateContext();
        var user = new User(Guid.NewGuid(), "harri40", "abcde", "Harry Jones", "hj@harrimail.com");
        harryId = user.Id;
        _context.Users.Add(user);
        _context.SaveChanges();
        _service = new(_context);
    }

    [TearDown]
    public void Teardown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task ExistsByUsernameReturnsTrueOnExistingUsername()
    {
        Assert.True(await _service.ExistsByUsernameAsync("harri40"));
    }

    [Test]
    public async Task ExistsByUsernameReturnsFalseOnNonExistentUsername()
    {
        Assert.False(await _service.ExistsByUsernameAsync("harri41"));
    }

    [Test]
    public async Task GetByUsernameReturnsExpectedUserOnExistingUsername()
    {
        var userFromDb = await _service.GetByUsernameAsync("harri40");
        Assert.AreEqual(userFromDb, new User(userFromDb.Id, "harri40", "abcde", "Harry Jones", "hj@harrimail.com"));
    }

    [Test]
    public async Task GetByUsernameThrowsOnNonExistentUsername()
    {
        var exception = await Assert.ThrowsAsync<EntityDoesNotExistException>(
            async () => await _service.GetByUsernameAsync("harri41")
        );

        Assert.AreEqual("No User with username \"harri41\" exists.", exception.Message);
    }

    [Test]
    public async Task GetByIdReturnsExpectedUserOnExistingId()
    {
        var userFromDb = await _service.GetByIdAsync(harryId);
        Assert.AreEqual(userFromDb, new User(harryId, "harri40", "abcde", "Harry Jones", "hj@harrimail.com"));
    }

    [Test]
    public async Task GetByIdThrowsOnNonExistentId()
    {
        var theId = Guid.NewGuid();
        var exception = await Assert.ThrowsAsync<EntityDoesNotExistException>(
            async () => await _service.GetByIdAsync(theId)
        );

        Assert.AreEqual($"No User with id \"{theId}\" exists.", exception.Message);
    }

    [Test]
    public async Task GetAllReturnsAllUsers()
    {
        List<User> expectedList = [new User(harryId, "harri40", "abcde", "Harry Jones", "hj@harrimail.com")];
        Assert.AreEqual(expectedList, await _service.GetAllAsync());
    }

    [Test]
    public async Task GetAllReturnsEmptyListIfNoUsers()
    {
        List<User> expectedList = [];
        _context.Users.Remove(_context.Users.First(u => u.Username == "harri40"));
        _context.SaveChanges();
        Assert.AreEqual(expectedList, await _service.GetAllAsync());
    }

    [Test]
    public async Task CreateUserCreatesUserIfNoUserWithThatUsername()
    {
        // Counter intuitive why this test doesn't break when adding password hashing.
        // It is because EF Core modifies the expectedUser reference.
        var expectedUser = new User(Guid.NewGuid(), "harri41", "abcde", "Harry Jones", "hj@harrimail.com");
        Assert.AreEqual(expectedUser, await _service.CreateAsync(expectedUser));
    }

    [Test]
    public async Task CreateUserThrowsOnExistingUsername()
    {
        var existingUser = new User(harryId, "harri40", "abcde", "Harry Jones", "hj@harrimail.com");
        var exception = await Assert.ThrowsAsync<EntityAlreadyExistsException>(
            async () => await _service.CreateAsync(existingUser)
        );

        Assert.AreEqual("A(n) User with username \"harri40\" already exists.", exception.Message);
    }

    [Test]
    public async Task UpdateUserUpdatesFieldsIfGivenUserWithExistingUsername()
    {
        var newHarry = new User(harryId, "harri40", "abcd", "Harri Jones", "hj@harriimail.com");
        var oldHarry = await _service.GetByUsernameAsync("harri40");
        await _service.UpdateAsync(newHarry);
        Assert.AreEqual(oldHarry, newHarry);
    }

    [Test]
    public async Task UpdateUserThrowsOnNonExistentUsername()
    {
        var fakeHarry = new User(Guid.NewGuid(), "harri41", "abcd", "Harri Jones", "hj@harriimail.com");

        var exception = await Assert.ThrowsAsync<EntityDoesNotExistException>(
            async () => await _service.UpdateAsync(fakeHarry)
        );

        Assert.AreEqual("No User with username \"harri41\" exists.", exception.Message);
    }

    [Test]
    public async Task DeleteByUsernameDeletesOnExistingUsername()
    {
        var existingUser = new User(harryId, "harri40", "abcde", "Harry Jones", "hj@harrimail.com");
        Assert.True(await _service.ExistsByUsernameAsync(existingUser.Username));
        await _service.DeleteByUsernameAsync(existingUser.Username);
        Assert.False(await _service.ExistsByUsernameAsync(existingUser.Username));
    }

    [Test]
    public async Task DeleteByUsernameThrowsOnNonExistentUsername()
    {
        var exception = await Assert.ThrowsAsync<EntityDoesNotExistException>(
            async () => await _service.DeleteByUsernameAsync("harri41")
        );

        Assert.AreEqual("No User with username \"harri41\" exists.", exception.Message);
    }
}
