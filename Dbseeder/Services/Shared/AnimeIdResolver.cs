// ITenraiApiClient is your existing interface
using Api.Tenrai;
using MyEfModels.Data;
using MyEfModels.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dbseeder.Services.Shared;

public class AnimeIdResolver
{
    private readonly MyDbContext _db;

    public AnimeIdResolver(MyDbContext db)
    {
        _db = db;
    }

    public async Task<List<int>> ResolveFromUserList(
        string username,
        string? startDate = null,
        string? status = null)
    {
        var userId = await _db.Users
            .Where(u => u.Username == username)
            .Select(u => (int?)u.Id)
            .FirstOrDefaultAsync();

        if (userId == null)
        {
            Console.WriteLine($"User with Username {username} is not in the db");
            return new List<int>();
        }

        var query = _db.UserList
            .Where(ul => ul.UserId == userId);

        if (!string.IsNullOrEmpty(startDate))
        {
            query = query.Where(ul => ul.StartDate != null &&
                                      ul.StartDate.CompareTo(startDate) >= 0);
        }

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(ul => ul.Status == status);
        }

        return await query
            .Select(ul => ul.Anime!.MalId)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<int>> ResolveFromAnimeTable(
        string? username = null,
        bool completed = true,
        string? startDate = null,
        string? finishDate = null,
        string? status = null,
        bool onlyNew = true,
        DateOnly? lastUpdate = null,
        int? startFrom = null)
    {
        // 1. Start your query from UserLists instead of Animes
        var query = _db.UserList.AsQueryable();

        // 2. Now every separate 'if' filters the exact same UserList row!
        if (username != null)
        {
            query = query.Where(ul => ul.User.Username == username);
        }

        if (completed)
        {
            query = query.Where(ul => ul.Status == "completed");
        }

        if (startDate != null)
        {
            query = query.Where(ul => ul.StartDate.CompareTo(startDate) >= 0);
        }
        if (finishDate != null)
        {
            query = query.Where(ul => ul.FinishDate.CompareTo(finishDate) >= 0);
        }

        if (status != null)
        {
            query = query.Where(ul => ul.Status == status);
        }

        // 3. Filters that belong to the Anime table can use navigation properties
        if (lastUpdate != null)
        {
            query = query.Where(ul => ul.Anime.LastTenraiUpdate < lastUpdate);
        }

        if (startFrom != null)
        {
            query = query.Where(ul => ul.Anime.MalId >= startFrom);
        }

        // 4. Finally, project to the Anime's MalId
        return await query
            .Select(ul => ul.Anime.MalId)
            .Distinct()
            .OrderBy(id => id)
            .ToListAsync();
    }


        public async Task<List<int>> ResolveFromCharacterTable(
        string? username = null,
        bool completed = true,
        string? startDate = null,
        string? finishDate = null,
        string? status = null,
        bool onlyNew = true,
        DateOnly? lastUpdate = null,
        int? startFromAnimeMalId = null)
    {
        var query = _db.Animes
                    .Include(a => a.AnimeCharacters)
                    .ThenInclude(ac => ac.Character)
                    .AsQueryable();

        if (username != null)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.User.Username == username));
        }
        if (completed)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.Status == "completed"));
        }

        if (startDate != null)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.StartDate.CompareTo(startDate) >= 0));
        }
        if (finishDate != null)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.FinishDate.CompareTo(finishDate) >= 0));
        }

        if (status != null)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.Status == status));
        }

        if (lastUpdate != null)
        {
            query = query.Where(a => a.LastTenraiUpdate < lastUpdate );
        }
        if (startFromAnimeMalId != null)
        {
            query = query.Where(a => a.MalId >= startFromAnimeMalId );
        }

        return await query
            .SelectMany(a => a.AnimeCharacters)
                .Select(ac => ac.Character.MalId)
            .Distinct()
            .OrderBy(id => id)
            .ToListAsync();
    }




        public async Task<List<int>> ResolveFromPersonTable(
        string? username = null,
        bool completed = true,
        string? startDate = null,
        string? finishDate = null,
        string? status = null,
        bool onlyNew = true,
        DateOnly? lastUpdate = null,
        int? startFromAnimeMalId = null)
    {
        IQueryable<Anime> query = _db.Animes.AsNoTracking();

        if (username != null)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.User.Username == username));
        }
        if (completed)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.Status == "completed"));
        }

        if (startDate != null)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.StartDate.CompareTo(startDate) >= 0));
        }
        if (finishDate != null)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.FinishDate.CompareTo(finishDate) >= 0));
        }

        if (status != null)
        {
            query = query.Where(a => a.UserLists.Any(ul => ul.Status == status));
        }

        if (lastUpdate.HasValue)
        {
            query = query.Where(a => a.LastTenraiUpdate < lastUpdate.Value);
        }

        if (startFromAnimeMalId.HasValue)
        {
            query = query.Where(a => a.MalId >= startFromAnimeMalId.Value);
        }

        // Extract Voice Actor Person IDs
        var vaPersonIds = query
            .SelectMany(a => a.AnimeCharacters)
            .SelectMany(ac => ac.VoiceActors)
            .Select(va => va.Person.MalId);

        // Extract Staff Person IDs
        var staffPersonIds = query
            .SelectMany(a => a.Staff)
            .Select(s => s.Person.MalId);

        // Combine both lists, remove duplicates, and sort
        var combinedQuery = vaPersonIds
            .Concat(staffPersonIds).Distinct();;

        return await combinedQuery
            .Distinct()
            .OrderBy(id => id)
            .ToListAsync();
    }

    
}
