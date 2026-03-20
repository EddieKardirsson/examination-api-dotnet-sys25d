using Microsoft.AspNetCore.Identity;
using VaporApi.Data.Entities;

namespace VaporApi.Data.Seed;

public static class SeedData
{
    
    #region SeedData
    public static async Task SeedAsync(this VaporDbContext dbContext)
    {
        if (dbContext.Games.Any())
        {
            Console.WriteLine("Database already seeded");
            return; // DB has already been seeded
        }
        
        Console.WriteLine("Seeding database...");
        
        bool hasBeenSeeded = false;
        
        var genres = dbContext.Genres.Any()
            ? dbContext.Genres.ToArray()
            : GenerateGenres();
        if (!dbContext.Genres.Any())
        {
            dbContext.Genres.AddRange(genres);
            hasBeenSeeded = true;
        }

        var publishers = dbContext.Publishers.Any()
            ? dbContext.Publishers.ToArray()
            : GeneratePublishers();
        if (!dbContext.Publishers.Any())
        {
            dbContext.Publishers.AddRange(publishers);
            hasBeenSeeded = true;
        }

        var developers = dbContext.Developers.Any()
            ? dbContext.Developers.ToArray()
            : GenerateDevelopers();
        if (!dbContext.Developers.Any())
        {
            dbContext.Developers.AddRange(developers);
            hasBeenSeeded = true;
        }

        if (hasBeenSeeded)
        {
            await dbContext.SaveChangesAsync(); // Save changes after seeding genres, publishers, and developers to ensure they have IDs for the games
            Console.WriteLine("Genres, publishers, and/or developers seeded successfully");
        }
        else
        {
            Console.WriteLine("No Genre, publisher, or developer data needed to save to database. Games will be seeded using existing data.");
        }
        
        var games = GenerateGames(genres, publishers, developers);
        dbContext.Games.AddRange(games);
        
        Console.WriteLine("Seed game data generated successfully, saving to database...");
        
        await dbContext.SaveChangesAsync();
        
        Console.WriteLine("Database seeded successfully");
    }

    private static Genre[] GenerateGenres()
    {
        Console.WriteLine("Generating genres...");
        
        var action = new Genre("Action", "Games that emphasize physical challenges, including hand-eye coordination and reaction time.");
        var adventure = new Genre("Adventure", "Games that involve exploration, exploration, and exploration. As well as 90's point-and-click adventures with puzzle solving.");
        var arcade = new Genre("Arcade", "Old school type of games that were very popular in the 80's and 90's.");
        var ecosim = new Genre("Economic Simulation", "Games where the player runs a business and manages resources or money.");
        var fighting = new Genre("Fighting", "Games where the player must fight against an opponent, very competitive and multiplayer friendly.");
        var fps = new Genre("First-Person Shooter", "Games where the player controls a character from a first-person perspective and shoots enemies and monsters.");
        var horror = new Genre("Horror", "Games where the player is in a nightmare.");
        var lifesim = new Genre("Life Simulation", "Games for players who enjoy real-life but with a twist.");
        var platformer = new Genre("Platformer", "Games where the player jumps from platform to platform in either 2D or 3D.");
        var puzzle = new Genre("Puzzle", "Games where the player must solve puzzles to progress.");
        var racing = new Genre("Racing", "Games where the player must race against other players in a race to the finish line.");
        var sports = new Genre("Sports", "Games where the player must compete against other players in a sports game.");
        var rpg = new Genre("Role-Playing Game", "Games where the player role-plays a character who interacts with the world around them.");
        var tps = new Genre("Third-Person Shooter", "Games where the player controls a character from a third-person perspective and shoots enemies and monsters.");
        var strategy = new Genre("Strategy", "Games where the player must use his brain to beat his opponents.");
        var survival = new Genre("Survival", "Games where the player must survive in a world with limited resources.");
        
        var genres = new[] 
        {
            action, adventure, arcade, ecosim, 
            fighting, fps, horror, lifesim, 
            platformer, puzzle, racing, sports, 
            rpg, tps, strategy, survival
        };
        
        Console.WriteLine("Genres generated successfully");
        return genres;
    }

    private static Publisher[] GeneratePublishers()
    {
        Console.WriteLine("Generating publishers...");
        
        var actiblizz = new Publisher("Activision Blizzard", "USA");
        var bethesda = new Publisher("Bethesda Softworks", "USA");
        var cdpr = new Publisher("CD Projekt Red", "Poland");
        var coffeestain = new Publisher("Coffee Stain Publishing", "Sweden");
        var deepsilver = new Publisher("Deep Silver", "Austria");
        var ea = new Publisher("Electronic Arts", "USA");
        var funcom = new Publisher("Funcom", "Norway");
        var frontier = new Publisher("Frontier Developments", "UK");
        var larian = new Publisher("Larian Studios", "Belgium");
        var paradox = new Publisher("Paradox Interactive", "Sweden");
        var owlcat = new Publisher("Owlcat Games", "Cyprus");
        var pearlabyss = new Publisher("Pearl Abyss", "South Korea");
        var rockstar = new Publisher("Rockstar Games", "USA");
        var scssoft = new Publisher("SCS Software", "Czech Republic");
        var sega = new Publisher("SEGA", "Japan");
        var squareenix = new Publisher("Square Enix", "Japan");
        var toplitz = new Publisher("Toplitz Productions", "Austria");
        var ubisoft = new Publisher("Ubisoft", "France");
        var valve = new Publisher("Valve Corporation", "USA");
        var warner = new Publisher("Warner Bros. Interactive Entertainment", "USA");
        var xbox = new Publisher("Microsoft Xbox", "USA");
        var xseed = new Publisher("XSEED Games", "Japan");

        var publishers = new[]
        {
            actiblizz, bethesda, cdpr, coffeestain,
            deepsilver, ea, funcom, frontier, 
            larian, paradox, owlcat, pearlabyss, 
            rockstar, scssoft, sega, squareenix, 
            toplitz, ubisoft, valve, warner, xbox, 
            xseed
        };
        
        Console.WriteLine("Publishers generated successfully");
        return publishers;
    }

    private static Developer[] GenerateDevelopers()
    {
        Console.WriteLine("Generating developers...");
        
        var bethesda = new Developer("Bethesda Softworks", "USA");
        var bioware = new Developer("BioWare", "USA");
        var cdpr = new Developer("CD Projekt Red", "Poland");
        var colossal = new Developer("Colossal Order", "Finland");
        var eacanada = new Developer("EA Canada", "Canada");
        var frontier = new Developer("Frontier Developments", "UK");
        var funcom = new Developer("Funcom", "Norway");
        var infityward = new Developer("Infinity Ward", "USA");
        var maxis = new Developer("Maxis", "USA");
        var owlcat = new Developer("Owlcat Games", "Cyprus");
        var pearlabyss = new Developer("Pearl Abyss", "South Korea");
        var playground = new Developer("Playground Games", "UK");
        var rendercube = new Developer("RenderCube", "Poland");
        var rockstar = new Developer("Rockstar North", "UK");
        var ryugagotoku = new Developer("Ryu Ga Gotoku Studio", "Japan");
        var scssoft = new Developer("SCS Software", "Czech Republic");
        var skyboxlabs = new Developer("Skybox Labs", "Canada");
        var sportsint = new Developer("Sports Interactive", "UK");
        var squareenix = new Developer("Square Enix", "Japan");
        var ubimontreal = new Developer("Ubisoft Montreal", "Canada");
        var warhorse = new Developer("Warhorse Studios", "Czech Republic");
        var zenimax = new Developer("Zenimax Online Studios", "USA");
        
        var developers = new[]
        {
            bethesda, bioware, cdpr, colossal,
            eacanada, frontier, funcom, infityward,
            maxis, owlcat, pearlabyss, playground,
            rendercube, rockstar, ryugagotoku, scssoft,
            skyboxlabs, sportsint, squareenix, ubimontreal,
            warhorse, zenimax
        };
        
        Console.WriteLine("Developers generated successfully");
        return developers;
    }
    
    private static Game[] GenerateGames(Genre[] genres, Publisher[] publishers, Developer[] developers)
    {
        Console.WriteLine("Generating games...");
    
        var genreIds = genres.ToDictionary(g => g.Name, g => g.Id, StringComparer.OrdinalIgnoreCase);
        var publisherIds = publishers.ToDictionary(p => p.Name, p => p.Id, StringComparer.OrdinalIgnoreCase);
        var developerIds = developers.ToDictionary(d => d.Name, d => d.Id, StringComparer.OrdinalIgnoreCase);
    
        static int ResolveId(Dictionary<string, int> map, string name, string entityType)
        {
            if (map.TryGetValue(name, out var id))
            {
                return id;
            }
    
            throw new InvalidOperationException($"Missing {entityType} seed reference: {name}");
        }
    
        int Genre(string name) => ResolveId(genreIds, name, nameof(Genre));
        int Publisher(string name) => ResolveId(publisherIds, name, nameof(Publisher));
        int Developer(string name) => ResolveId(developerIds, name, nameof(Developer));
    
        var games = new[]
        {
            new Game("Elder Scrolls Online", "A massive online fantasy world where millions of adventurers explore Tamriel together, discovering ancient ruins, battling powerful foes, and shaping their own heroic journey.", new DateOnly(2014, 4, 4), 19.99m, Developer("Zenimax Online Studios"), Publisher("Bethesda Softworks"), Genre("Role-Playing Game")),
            new Game("Cyberpunk 2077", "A futuristic open-world RPG set in Night City, where high-end cyberware, megacorporations, and desperate mercenaries collide in a world driven by style, choices, and consequences.", new DateOnly(2020, 12, 10), 59.99m, Developer("CD Projekt Red"), Publisher("CD Projekt Red"), Genre("Role-Playing Game")),
            new Game("Euro Truck Simulator 2", "A detailed trucking simulation that lets players haul cargo across Europe, manage their own logistics company, and explore vast road networks with realistic driving physics.", new DateOnly(2012, 10, 19), 19.99m, Developer("SCS Software"), Publisher("SCS Software"), Genre("Economic Simulation")),
            new Game("American Truck Simulator", "Travel across the American West as a long-haul trucker, delivering goods, expanding your company, and enjoying immersive landscapes and authentic truck handling.", new DateOnly(2016, 2, 2), 19.99m, Developer("SCS Software"), Publisher("SCS Software"), Genre("Economic Simulation")),
            new Game("Football Manager 2026", "A deep football management simulation where you control transfers, tactics, player development, and match-day decisions as you lead your club to glory.", new DateOnly(2025, 11, 1), 59.99m, Developer("Sports Interactive"), Publisher("SEGA"), Genre("Sports")),
            new Game("The Sims 3", "A life simulation experience where players shape families, build homes, pursue ambitions, and explore an open neighborhood full of storytelling possibilities.", new DateOnly(2009, 6, 2), 9.99m, Developer("Maxis"), Publisher("Electronic Arts"), Genre("Life Simulation")),
            new Game("Kingdom Come: Deliverance", "A realistic medieval RPG emphasizing authenticity, historical accuracy, and story-driven adventure through war-torn Bohemia.", new DateOnly(2018, 2, 13), 29.99m, Developer("Warhorse Studios"), Publisher("Deep Silver"), Genre("Role-Playing Game")),
            new Game("Kingdom Come: Deliverance 2", "A sequel expanding the medieval RPG experience with larger landscapes, enhanced combat realism, and an even more ambitious story grounded in historical events.", new DateOnly(2025, 10, 15), 59.99m, Developer("Warhorse Studios"), Publisher("Deep Silver"), Genre("Role-Playing Game")),
            new Game("Black Desert", "A visually stunning MMORPG known for action-heavy combat, expansive sandbox systems, and a world filled with trading, crafting, and exploration.", new DateOnly(2015, 7, 14), 9.99m, Developer("Pearl Abyss"), Publisher("Pearl Abyss"), Genre("Role-Playing Game")),
            new Game("Crimson Desert", "An immersive open-world action RPG set in a rugged frontier, blending cinematic storytelling with intense real-time combat and exploration.", new DateOnly(2026, 3, 19), 69.99m, Developer("Pearl Abyss"), Publisher("Pearl Abyss"), Genre("Action")),
            new Game("Cities: Skylines", "A modern city-building simulation offering deep management systems, large-scale construction tools, and freedom to design the metropolis of your dreams.", new DateOnly(2015, 3, 10), 29.99m, Developer("Colossal Order"), Publisher("Paradox Interactive"), Genre("Economic Simulation")),
            new Game("Dragon Age: Origins", "A dark fantasy RPG where players shape their hero’s journey through morally complex choices, tactical party combat, and richly written lore.", new DateOnly(2009, 11, 3), 29.99m, Developer("BioWare"), Publisher("Electronic Arts"), Genre("Role-Playing Game")),
            new Game("Yakuza 0", "A dramatic action-adventure set in 1980s Japan, blending intense street combat with emotional storytelling and eccentric side activities.", new DateOnly(2015, 3, 12), 19.99m, Developer("Ryu Ga Gotoku Studio"), Publisher("SEGA"), Genre("Action")),
            new Game("The Witcher 3: Wild Hunt", "A massive open-world RPG that follows Geralt of Rivia through political intrigue, monster hunting, and emotional character-driven storytelling.", new DateOnly(2015, 5, 19), 39.99m, Developer("CD Projekt Red"), Publisher("CD Projekt Red"), Genre("Role-Playing Game")),
            new Game("Medieval Dynasty", "A survival and village-building experience set in medieval Europe, mixing crafting, resource management, and generational progression.", new DateOnly(2021, 9, 23), 29.99m, Developer("RenderCube"), Publisher("Toplitz Productions"), Genre("Survival")),
            new Game("Pathfinder: Kingmaker", "A story-rich CRPG inspired by classic tabletop adventures, challenging players to explore dangerous lands and rule their own kingdom.", new DateOnly(2018, 9, 25), 24.99m, Developer("Owlcat Games"), Publisher("Owlcat Games"), Genre("Role-Playing Game")),
            new Game("Pathfinder: Wrath of the Righteous", "A grand CRPG saga featuring mythic powers, branching storylines, and large-scale crusades in a demon-infested world.", new DateOnly(2021, 9, 2), 39.99m, Developer("Owlcat Games"), Publisher("Owlcat Games"), Genre("Role-Playing Game")),
            new Game("Elite Dangerous", "A vast space simulation where players explore a realistic galaxy, trade goods, engage in dogfights, and choose their own destiny among the stars.", new DateOnly(2014, 12, 16), 29.99m, Developer("Frontier Developments"), Publisher("Frontier Developments"), Genre("Action")),
            new Game("Grand Theft Auto V", "A sprawling open-world crime adventure with three protagonists, high-speed action, and an ever-expanding online multiplayer world.", new DateOnly(2015, 4, 14), 29.99m, Developer("Rockstar North"), Publisher("Rockstar Games"), Genre("Action")),
            new Game("Red Dead Redemption 2", "An epic Western adventure following Arthur Morgan and the Van der Linde gang through a detailed world filled with danger, beauty, and moral complexity.", new DateOnly(2019, 11, 5), 59.99m, Developer("Rockstar North"), Publisher("Rockstar Games"), Genre("Action")),
            new Game("Rise of Nations", "A classic real-time strategy game that spans multiple eras, allowing players to build nations, expand territories, and wage large-scale wars.", new DateOnly(2003, 5, 20), 14.99m, Developer("Skybox Labs"), Publisher("Microsoft Xbox"), Genre("Strategy")),
            new Game("Final Fantasy VII", "A legendary JRPG featuring a world in conflict, memorable characters, and one of the most iconic narratives in gaming history.", new DateOnly(1997, 1, 31), 19.99m, Developer("Square Enix"), Publisher("Square Enix"), Genre("Role-Playing Game")),
            new Game("Assassin's Creed IV: Black Flag", "A swashbuckling open-world adventure mixing naval combat, assassinations, and exploration across the Caribbean.", new DateOnly(2013, 10, 29), 20.00m, Developer("Ubisoft Montreal"), Publisher("Ubisoft"), Genre("Action")),
            new Game("Conan Exiles", "A brutal survival experience set in the harsh Exiled Lands, where players craft, build, battle, and dominate a world inspired by Conan lore.", new DateOnly(2018, 5, 8), 39.99m, Developer("Funcom"), Publisher("Funcom"), Genre("Survival")),
            new Game("Call of Duty (2003)", "A cinematic WWII shooter that pioneered immersive battlefields and squad-focused combat.", new DateOnly(2003, 10, 29), 19.99m, Developer("Infinity Ward"), Publisher("Activision Blizzard"), Genre("First-Person Shooter")),
            new Game("EA SPORTS FC 26", "The next evolution of football simulation, featuring enhanced player animations, refined control systems, and global league authenticity.", new DateOnly(2026, 9, 27), 69.99m, Developer("EA Canada"), Publisher("Electronic Arts"), Genre("Sports")),
            new Game("Forza Horizon 5", "A high-speed open-world racing experience set in a vibrant recreation of Mexico, offering hundreds of cars and endless driving events.", new DateOnly(2021, 11, 9), 59.99m, Developer("Playground Games"), Publisher("Microsoft Xbox"), Genre("Racing")),
            new Game("The Elder Scrolls V: Skyrim", "An iconic open-world fantasy RPG where players explore vast landscapes, battle dragons, master magic, and forge their own legendary story.", new DateOnly(2011, 11, 11), 19.99m, Developer("Bethesda Softworks"), Publisher("Bethesda Softworks"), Genre("Role-Playing Game")),
            new Game("The Elder Scrolls IV: Oblivion", "A groundbreaking open-world RPG featuring a richly detailed fantasy world, deep character progression, and memorable quests.", new DateOnly(2006, 3, 20), 14.99m, Developer("Bethesda Softworks"), Publisher("Bethesda Softworks"), Genre("Role-Playing Game"))
        };
    
        Console.WriteLine("Games generated successfully");
        return games;
    }
    #endregion

    public static async Task SeedAuthAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        const string adminRole = "Admin";
        const string userRole = "User";
        
        if (!await roleManager.RoleExistsAsync(adminRole))
            await roleManager.CreateAsync(new IdentityRole(adminRole));
        
        if (!await roleManager.RoleExistsAsync(userRole))
            await roleManager.CreateAsync(new IdentityRole(userRole));
        
        const string adminEmail = "admin@vapor.local";
        const string adminPassword = "Admin123!";
        const string userEmail = "user@vapor.local";
        const string userPassword = "User123!";
        
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail, 
                Email = adminEmail, 
                EmailConfirmed = true
            };
            
            var createAdminResult = await userManager.CreateAsync(adminUser, adminPassword);
            if(!createAdminResult.Succeeded)
                throw new InvalidOperationException($"Failed to seed admin user: {string.Join("; ", createAdminResult.Errors.Select(e => e.Description))}");
        }
        
        if(!await userManager.IsInRoleAsync(adminUser, adminRole))
            await userManager.AddToRoleAsync(adminUser, adminRole);
        
        var standardUser = await userManager.FindByEmailAsync(userEmail);
        if (standardUser == null)
        {
            standardUser = new ApplicationUser
            {
                UserName = userEmail, 
                Email = userEmail, 
                EmailConfirmed = true
            };
            
            var createStandardUserResult = await userManager.CreateAsync(standardUser, userPassword);
            if(!createStandardUserResult.Succeeded)
                throw new InvalidOperationException($"Failed to seed standard user: {string.Join("; ", createStandardUserResult.Errors.Select(e => e.Description))}");
        }
        
        if(!await userManager.IsInRoleAsync(standardUser, userRole))
            await userManager.AddToRoleAsync(standardUser, userRole);
    }
}