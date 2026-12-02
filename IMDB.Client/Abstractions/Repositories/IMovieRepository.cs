using IMDB.Client.Models;

namespace IMDB.Client.Abstractions.Repositories;

public interface IMovieRepository
{
    Task<MovieCardModel> GetCard(long id);
    Task<List<MovieCardModel>> GetAll();
    Task<List<long>> SearchByName(string searchTerm); 
}
