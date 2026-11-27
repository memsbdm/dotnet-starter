using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Starter.Domain.Entities;
using Starter.Domain.ValueObjects;
using Starter.Infrastructure.Persistence;
using Starter.Infrastructure.Persistence.Interceptors;
using Starter.Infrastructure.Persistence.Repositories;

namespace Starter.IntegrationTests.Persistence;

public sealed class UserRepositoryTests : IDisposable
{
    private static readonly DateTimeOffset InitialTime = new(
        2026,
        11,
        27,
        12,
        0,
        0,
        TimeSpan.Zero);

    private SqliteConnection _connection = null!;
    private AppDbContext _dbContext = null!;
    private UserRepository _repository = null!;
    private FakeTimeProvider _timeProvider = null!;

    public UserRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _timeProvider = new FakeTimeProvider(InitialTime);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .AddInterceptors(new TimestampInterceptor(_timeProvider))
            .Options;

        _dbContext = new AppDbContext(options);
        _dbContext.Database.Migrate();

        _repository = new UserRepository(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task TryCreateUserPersistsAUserThatCanBeRetrieved()
    {
        var user = CreateUser("User@Example.com");

        var created = await _repository.TryCreateUser(user, CancellationToken.None);
        _dbContext.ChangeTracker.Clear();

        var byEmail = await _repository.GetUserByEmail(
            CreateEmail("user@example.com"),
            CancellationToken.None);
        var byId = await _repository.GetUserById(user.Id, CancellationToken.None);

        Assert.True(created);
        Assert.NotNull(byEmail);
        Assert.Equal(user.Id, byEmail.Id);
        Assert.Equal("user@example.com", byEmail.Email.Value);
        Assert.Equal("stored-hash", byEmail.PasswordHash);
        Assert.NotNull(byId);
        Assert.Equal(user.Id, byId.Id);
    }

    [Fact]
    public async Task IsEmailTakenReflectsPersistedUsers()
    {
        var email = CreateEmail("user@example.com");
        await _repository.TryCreateUser(
            new User(email, "stored-hash"),
            CancellationToken.None);

        var taken = await _repository.IsEmailTaken(email, CancellationToken.None);
        var available = await _repository.IsEmailTaken(
            CreateEmail("other@example.com"),
            CancellationToken.None);

        Assert.True(taken);
        Assert.False(available);
    }

    [Fact]
    public async Task TryCreateUserReturnsFalseForADuplicateEmail()
    {
        await _repository.TryCreateUser(
            CreateUser("user@example.com"),
            CancellationToken.None);

        var duplicateCreated = await _repository.TryCreateUser(
            CreateUser("USER@example.com"),
            CancellationToken.None);

        Assert.False(duplicateCreated);
        Assert.Equal(1, await _dbContext.Users.CountAsync());
    }

    [Fact]
    public async Task TimestampInterceptorSetsCreationAndUpdateTimes()
    {
        var user = CreateUser("user@example.com");
        await _repository.TryCreateUser(user, CancellationToken.None);

        Assert.Equal(InitialTime, user.CreatedAt);
        Assert.Equal(InitialTime, user.UpdatedAt);

        _timeProvider.Advance(TimeSpan.FromHours(2));
        user.PasswordHash = "updated-hash";
        await _dbContext.SaveChangesAsync();

        Assert.Equal(InitialTime, user.CreatedAt);
        Assert.Equal(InitialTime.AddHours(2), user.UpdatedAt);
    }

    private static User CreateUser(string email)
    {
        return new User(CreateEmail(email), "stored-hash");
    }

    private static Email CreateEmail(string value)
    {
        return Assert.IsType<Email>(Email.Create(value).Value);
    }
}
