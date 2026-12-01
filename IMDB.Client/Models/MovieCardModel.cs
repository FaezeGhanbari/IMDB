namespace IMDB.Client.Models;

public record MovieCardModel
{
    public long Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string MovieName { get; set; } = string.Empty;
    public int Year { get; set; }
    public double Rate { get; set; }
}

