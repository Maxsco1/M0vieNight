
using MovieNight.Infrastructure;

namespace MovieNight.Application;

public class MovieNightService(MovieNightDbContext context) : IMovieNightService
{
    private readonly MovieNightDbContext _context = context;
    public Task<Domain.Models.MovieNight> CreateAsync(Domain.Models.MovieNight movieNight, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<Domain.Models.MovieNight>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<Domain.Models.MovieNight>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Domain.Models.MovieNight> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(Domain.Models.MovieNight newMovieNight, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}