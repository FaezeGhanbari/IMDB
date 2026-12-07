using IMDB.Client.Abstractions.Repositories;
using IMDB.Client.Models;

namespace IMDB.Client.Persistent
{
    public class DummyMovieRepository : IMovieRepository
    {
        public async Task<List<MovieCardModel>> GetAll()
        {
            await Task.Delay(1500);
            return _DummyList;
        }

        public async Task<MovieCardModel> GetCard(long id)
        {
            return _DummyList.First(x => x.Id == id);
        }

        public async Task<List<MovieCardModel>> SearchByName(string searchTerm)
        {
            if (!string.IsNullOrEmpty(searchTerm))
            {
                List<MovieCardModel> MachingIds = _DummyList
                    .Where(x => x.MovieName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return MachingIds;
            }
            else
                return [];
        }

        public async Task<MovieDetailModel?> GetMovieDetail(long id)
        {
            await Task.Delay(0);
            var MovieDetail = _dummyDetailList.FirstOrDefault(x => x.Id == id);
            return MovieDetail;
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

        private readonly List<MovieDetailModel> _dummyDetailList =
        [
            new MovieDetailModel
            {
                Id = 1,
                ImageUrl = "/images/ant-man.jpg",
                MovieName = "Ant-Man",
                Rate = 7.2,
                Year = 2013,

                Description = "Armed with a super-suit with the astonishing ability to shrink in scale but increase in strength, cat burglar Scott Lang must embrace his inner hero and help his mentor, Dr. Hank Pym, pull off a plan that will save the world.",
                Time = 117,
                Director = "Peyton Reed",
                Country = ["United States"],
                Casts = ["Paul Rudd", "Michael Douglas", "Evangeline Lilly"],
                Genre = ["Action", "Adventure", "Sci-Fi"]
            },
            new MovieDetailModel
            {
                Id = 2,
                ImageUrl = "/images/avengers.jpg",
                MovieName = "Avengers",
                Rate = 9,
                Year = 2023,

                Description = "Earth's mightiest heroes must come together and learn to fight as a team if they are going to stop the mischievous Loki and his alien army from enslaving humanity.",
                Time = 143,
                Director = "Joss Whedon",
                Country = ["United States"],
                Casts = ["Robert Downey Jr.", "Chris Evans", "Scarlett Johansson"],
                Genre = ["Action", "Sci-Fi"]
            },
            new MovieDetailModel
            {
                Id = 3,
                ImageUrl = "/images/captain-marvel.jpg",
                MovieName = "Captain Marvel",
                Rate = 9.2,
                Year = 2024,

                Description = "Carol Danvers becomes one of the universe's most powerful heroes when Earth is caught in the middle of a galactic war between two alien races.",
                Time = 123,
                Director = "Anna Boden, Ryan Fleck",
                Country = ["United States", "Australia"],
                Casts = ["Brie Larson", "Samuel L. Jackson", "Ben Mendelsohn"],
                Genre = ["Action", "Adventure", "Sci-Fi"]
            },
            new MovieDetailModel
            {
                Id = 4,
                ImageUrl = "/images/Fantstic4.webp",
                MovieName = "Fantastic 4",
                Rate = 8.3,
                Year = 2025,

                Description = "A group of astronauts gain superpowers after a cosmic radiation exposure and must use them to oppose the plans of their enemy, Doctor Victor Von Doom.",
                Time = 106,
                Director = "Tim Story",
                Country = ["United States", "Germany"],
                Casts = ["Ioan Gruffudd", "Michael Chiklis", "Chris Evans"],
                Genre = ["Action", "Fantasy", "Sci-Fi"]
            },
            new MovieDetailModel
            {
                Id = 5,
                ImageUrl = "/images/iron-man.jpg",
                MovieName = "Iron Man",
                Rate = 8.6,
                Year = 2012,

                Description = "After being held captive in an Afghan cave, billionaire engineer Tony Stark creates a unique weaponized suit of armor to fight evil.",
                Time = 126,
                Director = "Jon Favreau",
                Country = ["United States"],
                Casts = ["Robert Downey Jr.", "Gwyneth Paltrow", "Terrence Howard"],
                Genre = ["Action", "Adventure", "Sci-Fi"]
            },
            new MovieDetailModel
            {
                Id = 6,
                ImageUrl = "/images/Shang-chi.jpg",
                MovieName = "Shang Chi",
                Rate = 7.9,
                Year = 2024,

                Description = "Shang-Chi, the master of weaponry-based Kung Fu, is forced to confront his past after being drawn into the Ten Rings organization.",
                Time = 132,
                Director = "Destin Daniel Cretton",
                Country = ["United States", "Australia"],
                Casts = ["Simu Liu", "Awkwafina", "Tony Leung"],
                Genre = ["Action", "Adventure", "Fantasy"]
            },
            new MovieDetailModel
            {
                Id = 7,
                ImageUrl = "/images/spider-man.jpg",
                MovieName = "Spider Man",
                Rate = 9.5,
                Year = 2026,

                Description = "Following the events of Avengers: Endgame, Spider-Man must step up to take on new threats in a world that has changed forever.",
                Time = 148,
                Director = "Jon Watts",
                Country = ["United States"],
                Casts = ["Tom Holland", "Zendaya", "Benedict Cumberbatch"],
                Genre = ["Action", "Adventure", "Sci-Fi"]
            },
            new MovieDetailModel
            {
                Id = 8,
                ImageUrl = "/images/thor.jpg",
                MovieName = "Thor",
                Rate = 8.9,
                Year = 2018,

                Description = "The powerful but arrogant god Thor is cast out of Asgard to live amongst humans in Midgard (Earth), where he soon becomes one of their finest defenders.",
                Time = 115,
                Director = "Kenneth Branagh",
                Country = ["United States"],
                Casts = ["Chris Hemsworth", "Anthony Hopkins", "Natalie Portman"],
                Genre = ["Action", "Fantasy"]
            },
            new MovieDetailModel
            {
                Id = 9,
                ImageUrl = "/images/thunder-bolets.jpg",
                MovieName = "Thunder Bolets",
                Rate = 7.8,
                Year = 2026,

                Description = "A group of antiheroes are caught in a deadly trap and must work together to survive, discovering they are pawns in a much larger game.",
                Time = 125,
                Director = "Jake Schreier",
                Country = ["United States"],
                Casts = ["Florence Pugh", "Sebastian Stan", "David Harbour"],
                Genre = ["Action", "Adventure", "Sci-Fi"]
            }
        ];
    }
}
