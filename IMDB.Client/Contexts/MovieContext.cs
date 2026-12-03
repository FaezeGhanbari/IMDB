using IMDB.Client.Abstractions.Repositories;
using IMDB.Client.Models;
using IMDB.Client.Models.Results;

namespace IMDB.Client.Contexts;

public class MovieContext
{
    private readonly IMovieRepository _movieRepository;

    public MovieContext(IMovieRepository movieRepository)
    {
        _movieRepository = movieRepository;
    }

    private List<MovieCardModel>? _movies;
    public List<MovieCardModel>? Movies
    {
        get => _movies;
        private set
        {
            if (ReferenceEquals(_movies, value)) return;
            _movies = value;
            MoviesChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public event EventHandler? MoviesChanged;

    public async Task<Result<MovieCardModel>> GetCard(long id)
    {
        try
        {
            var data = await _movieRepository.GetCard(id);
            return Result<MovieCardModel>.Success(data);
        }
        catch (Exception ex)
        {
            return Result<MovieCardModel>.Failure(ex.Message);
        }
    }

    public async Task GetAll()
    {
        Movies = await _movieRepository.GetAll();
    }

    public async Task SearchByName(string searchTerm)
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            Movies = await _movieRepository.SearchByName(searchTerm);
        }
        else
            await GetAll();
    }
}