    namespace MyEfModels.Entities;

public class AnimeScoreDistribution
{
    public int Id {get; set;}
    public int AnimeId { get; set; }
    public int Score { get; set; }
    public int Votes { get; set; }
    public string? Aired { get; set; }
    public decimal? Percentage { get; set; }
    public Anime? Anime { get; set; }


}
