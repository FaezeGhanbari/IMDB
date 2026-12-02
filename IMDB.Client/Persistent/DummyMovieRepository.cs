using IMDB.Client.Abstractions.Repositories;
using IMDB.Client.Models;

namespace IMDB.Client.Persistent
{
    public class DummyMovieRepository : IMovieRepository
    {
        public async Task<List<MovieCardModel>> GetAll()
        {
            await Task.Delay(1000);
            return _DummyList;
        }

        public async Task<MovieCardModel> GetCard(long id)
        {
            return _DummyList.FirstOrDefault(x => x.Id == id);
        }

        public async Task<List<long>> SearchByName(string searchTerm)
        {
            if (!string.IsNullOrEmpty(searchTerm))
            {
                List<long> MachingIds = _DummyList
                    .Where(x => x.MovieName.Contains(searchTerm,StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.Id)
                    .ToList();

                return MachingIds;
            }
            else
                return new List<long>();
        }

        private readonly List<MovieCardModel> _DummyList = [
            new MovieCardModel
            {
                Id = 1,
                ImageUrl = "/images/ant-man.jpg",
                MovieName = "Ant-Man",
                Rate = 7.2,
                Year = 2013
            },
            new MovieCardModel
            {
                Id = 2,
                ImageUrl = "/images/avengers.jpg",
                MovieName = "Avengers",
                Rate = 9,
                Year = 2023
            },
            new MovieCardModel
            {
                Id = 3,
                ImageUrl = "/images/captain-marvel.jpg",
                MovieName = "Captain Marvel",
                Rate = 9.2,
                Year = 2024
            },
            new MovieCardModel
            {
                Id = 4,
                ImageUrl = "/images/Fantstic4.webp",
                MovieName = "Fantastic 4",
                Rate = 8.3,
                Year = 2025
            },
            new MovieCardModel
            {
                Id = 5,
                ImageUrl = "/images/iron-man.jpg",
                MovieName = "Iron Man",
                Rate = 8.6,
                Year = 2012
            },
            new MovieCardModel
            {
                Id = 6,
                ImageUrl = "/images/Shang-chi.jpg",
                MovieName = "Shang Chi",
                Rate = 7.9,
                Year = 2024
            },
            new MovieCardModel
            {
                Id = 7,
                ImageUrl = "/images/spider-man.jpg",
                MovieName = "Spider Man",
                Rate = 9.5,
                Year = 2026
            },
            new MovieCardModel
            {
                Id = 8,
                ImageUrl = "/images/thor.jpg",
                MovieName = "Thor",
                Rate = 8.9,
                Year = 2018
            },
            new MovieCardModel
            {
                Id = 9,
                ImageUrl = "/images/thunder-bolets.jpg",
                MovieName = "Thunder Bolets",
                Rate = 7.8,
                Year = 2026
            }
        ];
    }
}
