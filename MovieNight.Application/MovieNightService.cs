
using Microsoft.EntityFrameworkCore;
using MovieNight.Domain.Exceptions;
using MovieNight.Infrastructure;

namespace MovieNight.Application;

public class MovieNightService(MovieNightDbContext context) : IMovieNightService
{
    private readonly MovieNightDbContext _context = context;
    public async Task<Domain.Models.MovieNight> CreateAsync(Domain.Models.MovieNight movieNight, CancellationToken cancellationToken = default)
    {
        if (await ExistsByIdAsync(movieNight.MovieNightId, cancellationToken))
        {
            throw new EntityAlreadyExistsException("MovieNight", "id", movieNight.MovieNightId);
        }

        _context.MovieNights.Add(movieNight);

        if (!(await _context.SaveChangesAsync(cancellationToken) > 0))
        {
            throw new ModifyFailedException("create", "MovieNight");
        }

        return movieNight;
    }

    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MovieNights
            .AnyAsync(mn => mn.MovieNightId == id, cancellationToken);
    }

    public async Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var movieNight = await GetByIdAsync(id, cancellationToken);
        _context.MovieNights.Remove(movieNight);
        if (!(await _context.SaveChangesAsync(cancellationToken) > 0))
        {
            throw new ModifyFailedException("delete", "MovieNight");
        }
    }

    public async Task<List<Domain.Models.MovieNight>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.MovieNights
            .Include(mn => mn.MovieShown)
            .Include(mn => mn.Host)
            .Include(mn => mn.Participants)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Domain.Models.MovieNight>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.MovieNights
            .Where(mn => mn.Host.Id == userId)
            .Include(mn => mn.MovieShown)
            .Include(mn => mn.Host)
            .Include(mn => mn.Participants)
            .ToListAsync(cancellationToken);
    }

    public async Task<Domain.Models.MovieNight> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MovieNights
            .Include(mn => mn.MovieShown)
            .Include(mn => mn.Host)
            .Include(mn => mn.Participants)
            .FirstOrDefaultAsync(mn => mn.MovieNightId == id, cancellationToken) ??
            throw new EntityDoesNotExistException("MovieNight", "MovieNightId", id.ToString());
    }

    public Task UpdateAsync(Domain.Models.MovieNight newMovieNight, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}