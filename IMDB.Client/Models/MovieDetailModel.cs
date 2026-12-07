namespace IMDB.Client.Models;

public class MovieDetailModel : MovieCardModel
{
    public string Description { get; set; } = string.Empty;
    public int Time { get; set; }
    public string Director { get; set; } = string.Empty;
    public List<string> Country { get; set; }
    public List<string> Casts { get; set; }
    public List<string> Genre { get; set; }
}

