using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using MyEfModels.Data;
using Polly;
using Dbseeder.Services;
using MyEfModels.Entities;
using Api.Mal;
using Api.Tenrai;
using Dbseeder.Services.Shared;
using Dbseeder.Services.Updaters;
using Challenges;


class Program
{
    static async Task Main(string[] args)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        string connectionString =
            builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found.");

        builder.Services.AddDbContext<MyDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        builder.Services.Configure<MalApiOptions>(
            builder.Configuration.GetSection("MalApi"));

        builder.Services.AddScoped<RankingGenre>();
        builder.Services.AddScoped<RankingStudio>();
        builder.Services.AddScoped<RankingImporter>();
        builder.Services.AddScoped<UserListImporter>();
        builder.Services.AddScoped<AnimeIdResolver>();
        builder.Services.AddScoped<AnimeUpdateOrchestrator>();
        builder.Services.AddScoped<TenraiRateLimiter>();
        builder.Services.AddScoped<CharacterDetailsService>();
        builder.Services.AddScoped<PersonDetailsService>();
        builder.Services.AddScoped<TenraiUsageService>();
        builder.Services.AddTransient<TenraiRequestCounterHandler>();

        builder.Services.AddHttpClient<IMalApiClient, MalApiClient>();
        builder.Services.AddHttpClient<ITenraiApiClient, TenraiApiClient>()
            .AddHttpMessageHandler<TenraiRequestCounterHandler>()
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
                PooledConnectionIdleTimeout = TimeSpan.FromSeconds(30),
                MaxConnectionsPerServer = 10
            })
            .AddTransientHttpErrorPolicy(policy =>
                policy.WaitAndRetryAsync(3, retry => TimeSpan.FromSeconds(2)));



        builder.Services.AddHttpClient<AnimeChallengeRepository>();

        builder.Services.AddScoped<MatchingChallenge>();








        var app = builder.Build();






        using (var scope = app.Services.CreateScope())
        {
            var tenraiOrchestrator = scope.ServiceProvider.GetRequiredService<AnimeUpdateOrchestrator>();
            var resolver = scope.ServiceProvider.GetRequiredService<AnimeIdResolver>();
            var db = scope.ServiceProvider.GetRequiredService<MyDbContext>();

            var mal = scope.ServiceProvider.GetRequiredService<IMalApiClient>();
            var tenrai = scope.ServiceProvider.GetRequiredService<ITenraiApiClient>();




            var rankingImporter = scope.ServiceProvider.GetRequiredService<RankingImporter>();
            var userListimporter = scope.ServiceProvider.GetRequiredService<UserListImporter>();


            var characterDetailsUpdate = scope.ServiceProvider.GetRequiredService<CharacterDetailsService>();
            var PersonDetailsUpdate = scope.ServiceProvider.GetRequiredService<PersonDetailsService>();

            // await rankingImporter.ImportRankingAsync("all");

            List<string> users4 = new List<string> {"username", "Albatrossical", "pilveke", "Malin28", "fraideii", "nyomdalee", "Sol", "Punkero", "redincall", "AWC_mod", "pokitos", "Dragonas77", "Cauliflower", "Ranacchi", "Masterbos175", "blurubberlizard", "KingYoshi", "morikumori", "kallah", "Nymeew", "FateXBlood", "jeffu", "Akami_Ka", "Squin", "adamnn", "myuniquename", "gingermoon", "Kanijo", "Aeradae", "Luffy_15", "Ykoz", "Zekkenshin", "is_peque", "Chipp_Dipp", "nerfsunny", "d3ni4l", "KarmaSlyr", "zombie_pegasus", "CutieZia", "barnabasdudda", "nightfury10", "mellio1238", "Twintail_Daemon", "HEIKE7000", "Catexia", "GaryMod2005", "Gonaiorica", "BeanChagBear", "Sam565", "lifeiscrazy", "Aelyriel", "seoby", "cornflakegod", "Edd601", "Srdzfdxtfyufk", "real_slim_jadey", "_kasumi", "HaruHaruMon", "Yuki135", "Harisrox", "symeon_a", "ClassyPenguino", "Karinara", "Bri", "Ks_rai", "neko809", "Bell_cz", "Hexcellion", "crazybob1215", "Mensualite", "Yamcha17", "Ylienna", "BredMaker", "2Trace-Rail9", "Samus", "Yterbium", "BLIJF", "inim", "parumyuura", "Barbie69", "Trap_Traps_Traps", "blackmagemasta", "tamochinnn", "Momokolo", "VonPeco", "AngelShiva", "aflyingjackie", "thegoishady", "Canaan", "dhrvrathre", "Rinarin", "dan-delion", "TieboRiri", "eirian_j", "TokyoFell", "xLunaDragon", "ssjjfar", "FurryLilProblem", "acestrawbs", "YayakoChii", "wuvii", "Franchowo", "Soone", "Clover", "hinagatari", "KuzKan", "kokusu", "mozgow", "Arashiiiii", "Neko-Hoshishima", "Devil_sorrow", "wedsa5", "LyLord", "ToumaTachibana", "Hirako179", "Genovia_", "Jhiday", "kta_99", "somnina", "BIGMatthew182", "NekoEvie", "nyanko", "Szrebi", "Nysse", "DayBuckzo", "JmePenseBonne", "zhabnica", "dyof00", "CsillaLoli", "Majerinodino", "okayyoga", "Shuichi2", "Caguamarin", "SheyCroix", "cyanbin", "KatjieKat", "Kojiamko", "Plate", "sandro88", "ScarletCelestial", "Diaspore", "UniqueOtaku101", "MEW2908", "scrouge", "Godzillaa_", "Rei_bei_"};
            List<string> users3 = new List<string> {"DayBuckzo", "AppleIceCream", "quercifolia"};
            List<string> users5 = new List<string> {"Ykoz"};
            List<string> users2 = new List<string> {"Rage_Beat06", "Genovia_", "Fluffalov", "CsillaLoli", "bigdud24"};
            List<string> users = new List<string> {"smemorato"};

            var animeDetailsupdater = new AnimeDetailsUpdater(tenrai, db);
            var animeStatisticsupdater = new AnimeStatisticsUpdater(tenrai, db);
            var animeRecommendationsUpdater = new AnimeRecommendationUpdater(tenrai, db);
            var animeCharacterUpdater = new AnimeCharacterUpdater(tenrai, db);
            var animeStaffupdater = new AnimeStaffUpdater(tenrai, db);
            var animeReviewsUpdater = new AnimeReviewsUpdater(tenrai, db);
            var animeEpisodesUpdater = new AnimeEpisodesUpdater(tenrai, db);
            var characterDetailsUpdater = new CharacterDetailsUpdater(tenrai, db);
            var personDetailsUpdater = new PersonDetailsUpdater(tenrai, db);


            var allAnimeIds = new HashSet<int>(); 
            var allCharacterIds = new HashSet<int>();
            var allPersonIds = new HashSet<int>();


            foreach (string user in users)
            {
                await userListimporter.ImportUserListAsync("", user);

                //var ids = await resolver.ResolveFromAnimeTable(username: user , finishDate: "2026-01-01");
                //var characterIds = await resolver.ResolveFromCharacterTable(username: user, finishDate: "2026-01-01");
                //var personsIds = await resolver.ResolveFromPersonTable(username: user, finishDate: "2026-01-01");

                var ids = await resolver.ResolveFromAnimeTable(username: user );
                var characterIds = await resolver.ResolveFromCharacterTable(username: user);
                var personsIds = await resolver.ResolveFromPersonTable(username: user);


                allAnimeIds.UnionWith(ids);
                allCharacterIds.UnionWith(characterIds);
                allPersonIds.UnionWith(personsIds);
            }
            


            // 3. Run the orchestrator
            //await tenraiOrchestrator.RunAsync(allPersonIds, personDetailsUpdater);
            //  await tenraiOrchestrator.RunAsync(allAnimeIds, animeDetailsupdater);
            await tenraiOrchestrator.RunAsync(allAnimeIds, animeStatisticsupdater);
            
            //await tenraiOrchestrator.RunAsync(allAnimeIds, animeRecommendationsUpdater);
            //await tenraiOrchestrator.RunAsync(allAnimeIds, animeStaffupdater);
            //await tenraiOrchestrator.RunAsync(allAnimeIds, animeReviewsUpdater);
            // await tenraiOrchestrator.RunAsync(allAnimeIds, animeCharacterUpdater);
            // await tenraiOrchestrator.RunAsync(allAnimeIds, animeDetailsupdater);
            //await tenraiOrchestrator.RunAsync(allCharacterIds, characterDetailsUpdater)


            // await animeCharacterUpdate.UpdateAnimeCharacter("smemorato");
            // await animeStaffUpdate.UpdateAnimeStaff("smemorato");
            // await characterDetailsUpdate.UpdateCharacterDetails("smemorato");




        }



        // using (var scope = app.Services.CreateScope())
        // {
        //     // 2. Resolve MatchingChallenge from the scope
        //     var matchingChallenge = scope.ServiceProvider.GetRequiredService<MatchingChallenge>();

        //     // 3. Execute the challenge with your arguments
        //     string mediaType = "TV"; // or "Movie"
        //     DateOnly startDate = new DateOnly(2025, 6, 26);
        //     string username = "smemorato";

        //     try
        //     {
        //         await matchingChallenge.RunMatchingChallenge(mediaType, startDate, username, 13);
        //         Console.WriteLine("Matching Challenge completed successfully!");
        //     }
        //     catch (KeyNotFoundException ex)
        //     {
        //         Console.WriteLine($"Error: {ex.Message}");
        //     }
        // }

    }
}
