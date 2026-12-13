using MyEfModels.Entities;
using Api.Tenrai.Dtos.Anime;

namespace MyEfModels.Mapping.Tenrai;

public static class AnimeScoreDistributionMapping
{
    public static AnimeScoreDistribution ToEntity(Anime anime, TenraiScoreStatsDto animeScoreStatesDto)
    {
        return new AnimeScoreDistribution
        {
            Anime = anime,
            AnimeId = anime.Id,
            Score = animeScoreStatesDto.Score,
            Votes = animeScoreStatesDto.Votes,
            Percentage = animeScoreStatesDto.Percentage


        };
    }

    public static void UpdateEntity(
        AnimeScoreDistribution entity,
        TenraiScoreStatsDto animeScoreStatesDto
        )
    {
            entity.Score = animeScoreStatesDto.Score;
            entity.Votes = animeScoreStatesDto.Votes;
            entity.Percentage = animeScoreStatesDto.Percentage;
    }
}

