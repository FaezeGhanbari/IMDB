using IMDB.Client.Abstractions.Repositories;
using IMDB.Client.Models;

namespace IMDB.Client.Persistent;

public class MovieRepository : IMovieRepository
{
    public Task<List<MovieCardModel>> GetAll()
    {
        throw new NotImplementedException();
    }

    public Task<MovieCardModel> GetCard(long id)
    {
        throw new NotImplementedException();
    }

    public Task<MovieDetailModel?> GetMovieDetail(long id)
    {
        throw new NotImplementedException();
    }

    public Task<List<MovieCardModel>> SearchByName(string searchTerm)
    {
        throw new NotImplementedException();
    }
}
