using IMDB.Client.Abstractions.Repositories;
using IMDB.Client.Models;

namespace IMDB.Client.Persistent
{
    public class DummyMovieRepository : IMovieRepository
    {
        public async Task<List<MovieCardModel>> GetAll()
        {
            return _DummyList;
        }

        public async Task<MovieCardModel> GetCard(long id)
        {
            return _DummyList.Where(x => x.Id == id).First();
        }

        private readonly List<MovieCardModel> _DummyList = [
            new MovieCardModel
            {
                Id = 1,
                ImageUrl = "",
                MovieName = "Test",
                Rate = 10,
                Year = 1995
            },
            new MovieCardModel
            {
                Id = 2,
                ImageUrl = "",
                MovieName = "Test 2",
                Rate = 9,
                Year = 2023
            }
        ];
    }
}
