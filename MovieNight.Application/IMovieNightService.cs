namespace MovieNight.Application;

public interface IMovieNightService
{
    Task<Domain.Models.MovieNight> CreateAsync(Domain.Models.MovieNight movieNight, CancellationToken cancellationToken = default);
    Task<Domain.Models.MovieNight> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Domain.Models.MovieNight>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<Domain.Models.MovieNight>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Domain.Models.MovieNight newMovieNight, CancellationToken cancellationToken = default);
    Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
}