using Api.Tenrai;
using MyEfModels.Data;
using MyEfModels.Entities;
using Microsoft.EntityFrameworkCore;
using MyEfModels.Mapping.Tenrai;
using System.Text.Json;
using Api.Tenrai.Dtos.Response;
using Dbseeder.Services.Shared;
using System.IO.Compression;

namespace Dbseeder.Services;

public class PersonDetailsUpdater: AnimeUpdaterBase<TenraiPersonDetailsResponseDto>
{
    public PersonDetailsUpdater(ITenraiApiClient tenrai, MyDbContext db)
        : base(tenrai, db) {}

    public override async Task<TenraiPersonDetailsResponseDto?> FetchDto(int id)
    {
        var response = await _tenrai.GetPersonDetails(id);
        return response;
    }

    public override async Task ApplyUpdate(int id, TenraiPersonDetailsResponseDto dto)
    {
        var personDto= dto.Data;

        var person = await _db.Persons
                .FirstOrDefaultAsync(a => a.MalId == id);

        if (person == null)
        {
            // for now i will ony add anime then doing full anime search anything else will be ignored
            return;
        }


        if (person == null)
        {
            person = TenraiPersonDetailsMapping.ToEntity(personDto);
            _db.Persons.Add(person);
        }
        else
        {
            TenraiPersonDetailsMapping.UpdateEntity(person, personDto);
        }

        // for now i will not add anime relations


        
        await _db.SaveChangesAsync();
    }

        
}
