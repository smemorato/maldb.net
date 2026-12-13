using Api.Tenrai;
using MyEfModels.Data;
using MyEfModels.Entities;
using Microsoft.EntityFrameworkCore;
using MyEfModels.Mapping;
using System.Text.Json;
using Api.Tenrai.Dtos.Anime;
using MyEfModels.Mapping.Tenrai;
using Api.Tenrai.Dtos.Response;
using Dbseeder.Services.Shared;
using System.Formats.Tar;



namespace Dbseeder.Services.Updaters;

public class AnimeStatisticsUpdater : AnimeUpdaterBase<TenraiAnimeStatisticsResponseDto>
{
    public AnimeStatisticsUpdater(ITenraiApiClient tenrai, MyDbContext db)
        : base(tenrai, db) {}

    public override async Task<TenraiAnimeStatisticsResponseDto?> FetchDto(int id)
    {
        // Fetch first page
        var response = await _tenrai.GetAnimeStatisticsAsync(id);
        return response;
    }

    public override async Task ApplyUpdate(int id, TenraiAnimeStatisticsResponseDto dto)
    {
        Console.WriteLine($"Updating Statistics for  anime {id}");
        var anime = await _db.Animes
                .Include(a => a.AnimeScoreDistribution)
                .FirstOrDefaultAsync(a => a.MalId == id);
        
        var allDtoIds = new HashSet<int>();
        var current = dto;
        if (anime == null)
            {
                // for now i will ony add anime then doing full anime search anything else will be ignored
                return;
            }

        var animeStats = current.Data;    
        int page = 1;
        

        anime.WatchingCount = animeStats.Watching;
        anime.CompletedCount = animeStats.Completed;
        anime.OnHoldCount = animeStats.On_Hold;
        anime.DroppedCount = animeStats.Dropped;
        anime.ListUserCount = animeStats.Total;

        foreach (var recDto in animeStats.Scores)
        {
            // MAL recommended anime ID
            int ScoreId = recDto.Score;
            allDtoIds.Add(ScoreId);


            // Check if recommendation already exists
            var existing = anime.AnimeScoreDistribution
                .FirstOrDefault(e => e.Score == ScoreId);

            if (existing == null)
            {

                // Create new recommendation
                var entity = AnimeScoreDistributionMapping.ToEntity(
                    anime,
                    recDto);

                anime.AnimeScoreDistribution.Add(entity);
                _db.AnimeScoresDistribution.Add(entity);
            }
            else
            {
                AnimeScoreDistributionMapping.UpdateEntity(existing, recDto);
            }
        }

        
        
        // Remove reviews not present in ANY page
        var toRemove = anime.AnimeScoreDistribution
            .Where(r => !allDtoIds.Contains(r.Score))
            .ToList();

        foreach (var rem in toRemove)
        {
            anime.AnimeScoreDistribution.Remove(rem);
            _db.AnimeScoresDistribution.Remove(rem);
        }


    }



}
