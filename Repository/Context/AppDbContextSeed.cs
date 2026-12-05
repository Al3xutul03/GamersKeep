using Microsoft.EntityFrameworkCore;
using Repository.Entity;
using Repository.Enums.Types;

namespace Repository.Context;

public static class AppDbContextSeed
{
    public static void SeedData(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        // Valid BCrypt hash (cost 11) for default local/test password: "Admin123!"
        const string defaultPasswordHash = "$2a$11$JgIdZAb7GLlta0dQy2uBYebWQ.hM8CRMZh5Jo4XU.JDc0mYM7VnZq";

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "AlexGamer",
                Email = "alex@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = false,
                Settings = "{}",
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new User
            {
                Id = 2,
                Name = "MariaBoard",
                Email = "maria@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = false,
                Settings = "{}",
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new User
            {
                Id = 3,
                Name = "DanDice",
                Email = "dan@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = false,
                Settings = "{}",
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new User
            {
                Id = 4,
                Name = "AdminMaster",
                Email = "admin1@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = true,
                Settings = "{}",
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new User
            {
                Id = 5,
                Name = "KeeperAdmin",
                Email = "admin2@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = true,
                Settings = "{}",
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new User
            {
                Id = 6,
                Name = "ElenaRPG",
                Email = "elena@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = false,
                RefreshToken = "seed-refresh-token-active-elena-001",
                RefreshTokenExpiryTime = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                Settings = "{}",
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new User
            {
                Id = 7,
                Name = "VladStrategist",
                Email = "vlad@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = false,
                RefreshToken = "seed-refresh-token-expired-vlad-002",
                RefreshTokenExpiryTime = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                Settings = "{}",
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new User
            {
                Id = 8,
                Name = "IoanaMeeple",
                Email = "ioana@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = false,
                Settings = "{}",
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new User
            {
                Id = 9,
                Name = "AndreiNewbie",
                Email = "andrei@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = false,
                Settings = "{}",
                CreatedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 10,
                Name = "MihaiInactive",
                Email = "mihai.deleted@gamerskeep.com",
                PasswordHash = defaultPasswordHash,
                IsAdmin = false,
                Settings = "{}",
                CreatedAt = seedDate,
                UpdatedAt = new DateTime(2026, 11, 15, 12, 0, 0, DateTimeKind.Utc),
                DeletedAt = new DateTime(2026, 11, 15, 12, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Strategy", Slug = "strategy", Description = "Games focused on tactical planning, resource management, and strategic decision-making.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 2, Name = "Crime & Mystery", Slug = "crime-and-mystery", Description = "Investigative games involving deduction, solving crimes, and uncovering secrets.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 3, Name = "Family", Slug = "family", Description = "Accessible and engaging games suitable for players of all ages to enjoy together.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 4, Name = "Children", Slug = "children", Description = "Simple, fun, and educational games designed specifically for younger players.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 5, Name = "Two Players", Slug = "two-players", Description = "Games designed or balanced specifically for head-to-head or cooperative two-player experiences.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 6, Name = "Travel Sized", Slug = "travel-sized", Description = "Compact and portable games ideal for playing on the go.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 7, Name = "Party", Slug = "party", Description = "Social, fast-paced games built for larger groups and lively gatherings.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 8, Name = "Cooperative", Slug = "cooperative", Description = "Games where players work together as a team against the game itself.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 9, Name = "TTRPG", Slug = "ttrpg", Description = "Tabletop Role-Playing Games including rulebooks, adventures, and dice.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 10, Name = "Board Game", Slug = "board-game", Description = "Classic and modern tabletop board games.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 11, Name = "Trading Card Game", Slug = "trading-card-game", Description = "Collectible and trading card games, booster packs, and starter decks.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 12, Name = "Wargame", Slug = "wargame", Description = "Tabletop miniature wargaming sets, rules, and army expansions.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 13, Name = "Puzzle", Slug = "puzzle", Description = "Jigsaw puzzles, 3D puzzles, and logic brainteasers.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 14, Name = "Accessory", Slug = "accessory", Description = "Gaming accessories including card sleeves, playmats, dice towers, and organizers.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 15, Name = "Painting Supplies", Slug = "painting-supplies", Description = "Acrylic paints, brushes, primers, and hobby tools for miniature painting.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 16, Name = "Miniatures", Slug = "miniatures", Description = "Unpainted and pre-painted plastic, resin, and metal miniatures.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 17, Name = "Terrain", Slug = "terrain", Description = "3D tabletop terrain, battle mats, and scenery for RPGs and wargames.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 18, Name = "Fantasy", Slug = "fantasy", Description = "Games set in magical worlds of dragons, dungeons, and mythical creatures.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 19, Name = "Sci-Fi", Slug = "sci-fi", Description = "Futuristic games featuring space exploration, cybernetics, and alien civilizations.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 20, Name = "Horror", Slug = "horror", Description = "Suspenseful and dark-themed games of survival, monsters, and the occult.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 21, Name = "Mystery", Slug = "mystery", Description = "Enigmatic games centered around riddles, hidden identities, and suspense.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 22, Name = "Romance", Slug = "romance", Description = "Games focusing on relationships, dating sim mechanics, and storytelling.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 23, Name = "Adventure", Slug = "adventure", Description = "Exploration-driven games with quests, storytelling, and character progression.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 24, Name = "Historical", Slug = "historical", Description = "Games inspired by real-world historical eras, battles, and civilizations.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 25, Name = "Other", Slug = "other", Description = "Miscellaneous tabletop items, novelty gifts, and merchandise.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Category { Id = 26, Name = "Promoții Sezoniere (Arhivat)", Slug = "promotii-sezoniere-arhivat", Description = "Categorie arhivată pentru campanii promoționale încheiate.", CreatedAt = seedDate, UpdatedAt = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc), DeletedAt = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Catan", AgeRating = AgeRatingType.SevenPlus, Price = 189.99m, Stock = 15, Description = "Trade, build, and settle the island of Catan in this modern classic strategy board game.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 2, Name = "Carcassonne", AgeRating = AgeRatingType.SevenPlus, Price = 149.50m, Stock = 20, Description = "Tile-placement game where players build medieval landscapes and deploy followers.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 3, Name = "Ticket to Ride: Europe", AgeRating = AgeRatingType.SevenPlus, Price = 219.00m, Stock = 12, Description = "Cross-country train adventure across historic European cities.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 4, Name = "Terraforming Mars", AgeRating = AgeRatingType.TwelvePlus, Price = 299.99m, Stock = 10, Description = "Compete as corporations to transform Mars into a habitable planet.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 5, Name = "Gloomhaven", AgeRating = AgeRatingType.SixteenPlus, Price = 699.00m, Stock = 5, Description = "Epic cooperative campaign of tactical dungeon-crawling in a persistent dark fantasy world.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 6, Name = "Pandemic", AgeRating = AgeRatingType.SevenPlus, Price = 179.90m, Stock = 18, Description = "Work together as a disease control team to save humanity from four deadly outbreaks.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 7, Name = "7 Wonders Duel", AgeRating = AgeRatingType.TwelvePlus, Price = 139.00m, Stock = 22, Description = "Head-to-head civilization building card game for two players.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 8, Name = "Codenames", AgeRating = AgeRatingType.TwelvePlus, Price = 95.00m, Stock = 30, Description = "Social word deduction party game of rival spymasters and secret agents.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 9, Name = "Dixit", AgeRating = AgeRatingType.SevenPlus, Price = 159.00m, Stock = 16, Description = "Creative storytelling game using beautifully illustrated surrealist cards.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 10, Name = "Azul", AgeRating = AgeRatingType.SevenPlus, Price = 195.00m, Stock = 14, Description = "Draft colorful ceramic tiles to decorate the Royal Palace of Evora.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 11, Name = "Wingspan", AgeRating = AgeRatingType.TwelvePlus, Price = 275.00m, Stock = 9, Description = "Engine-building board game about attracting diverse bird species to wildlife preserves.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 12, Name = "Scythe", AgeRating = AgeRatingType.SixteenPlus, Price = 399.00m, Stock = 7, Description = "Alternate-history 1920s strategy game of farming, mechs, and territory control.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 13, Name = "Root", AgeRating = AgeRatingType.TwelvePlus, Price = 289.00m, Stock = 11, Description = "Asymmetric woodland wargame of adventure and might.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 14, Name = "Arkham Horror: The Card Game", AgeRating = AgeRatingType.SixteenPlus, Price = 295.00m, Stock = 8, Description = "Cooperative living card game of cosmic horror and eldritch mystery.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 15, Name = "Sherlock Holmes Consulting Detective", AgeRating = AgeRatingType.TwelvePlus, Price = 235.00m, Stock = 6, Description = "Cooperative crime investigation game set in Victorian London.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 16, Name = "Dungeons & Dragons: Player's Handbook", AgeRating = AgeRatingType.TwelvePlus, Price = 229.00m, Stock = 25, Description = "Essential core rulebook for creating characters and playing the world's greatest TTRPG.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 17, Name = "Dungeons & Dragons: Monster Manual", AgeRating = AgeRatingType.TwelvePlus, Price = 229.00m, Stock = 20, Description = "Bestiary filled with iconic fantasy creatures, dragons, and villains.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 18, Name = "Call of Cthulhu: Keeper Rulebook", AgeRating = AgeRatingType.SixteenPlus, Price = 249.00m, Stock = 12, Description = "Core rulebook for Lovecraftian horror investigative roleplaying.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 19, Name = "Magic: The Gathering - Foundations Starter Kit", AgeRating = AgeRatingType.TwelvePlus, Price = 99.00m, Stock = 35, Description = "Two ready-to-play 60-card decks designed to learn Magic: The Gathering.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 20, Name = "Huse pentru cărți – Roșu", AgeRating = AgeRatingType.ThreePlus, Price = 49.00m, Stock = 50, Description = "Set de 100 de huse mate de culoare roșie, care protejează cărțile de joc de uzură și zgârieturi.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 21, Name = "Tavă de zaruri din catifea", AgeRating = AgeRatingType.ThreePlus, Price = 69.00m, Stock = 40, Description = "Tavă pliabilă căptușită cu catifea, care ține zarurile pe masă și reduce zgomotul aruncărilor.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 22, Name = "Cutie de depozitare pentru cărți", AgeRating = AgeRatingType.ThreePlus, Price = 79.00m, Stock = 30, Description = "Cutie rigidă cu capac magnetic, în care încap până la 400 de cărți protejate cu huse.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 24, Name = "Set de 7 zaruri poliedrice", AgeRating = AgeRatingType.TwelvePlus, Price = 59.00m, Stock = 60, Description = "Set complet de zaruri pentru jocuri de rol (d4, d6, d8, d10, d%, d12 și d20), cu pungă de transport.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 25, Name = "Paravan pentru Dungeon Master", AgeRating = AgeRatingType.TwelvePlus, Price = 119.00m, Stock = 20, Description = "Paravan pliabil cu trei panouri, care ascunde notițele Maestrului de Joc și are tabele de reguli pe partea dinspre Maestru.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 26, Name = "Caiete cu fișe de personaj", AgeRating = AgeRatingType.TwelvePlus, Price = 45.00m, Stock = 40, Description = "Bloc cu 30 de fișe de personaj pentru jocuri de rol fantasy, tipărite pe hârtie groasă.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 29, Name = "Set de pensule pentru miniaturi", AgeRating = AgeRatingType.TwelvePlus, Price = 95.00m, Stock = 30, Description = "Set de 5 pensule cu fire sintetice, pentru acoperire, uscat și detalii fine.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 30, Name = "Miniatură nevopsită: Dragon", AgeRating = AgeRatingType.TwelvePlus, Price = 145.00m, Stock = 12, Description = "Miniatură detaliată din plastic, pregătită pentru pictat, ideală pentru aventuri fantasy.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 33, Name = "Cană cu temă de zaruri", AgeRating = AgeRatingType.ThreePlus, Price = 55.00m, Stock = 40, Description = "Cană ceramică de 330 ml, decorată cu zaruri poliedrice.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 34, Name = "Tricou Gamer's Keep", AgeRating = AgeRatingType.ThreePlus, Price = 99.00m, Stock = 35, Description = "Tricou din bumbac, cu emblema magazinului.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 35, Name = "Poster cu o hartă fantasy", AgeRating = AgeRatingType.ThreePlus, Price = 69.00m, Stock = 30, Description = "Poster A2 cu o hartă fantasy desenată în detaliu, potrivit pentru camera de joc.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 36, Name = "Huse pentru cărți – Albastru", AgeRating = AgeRatingType.ThreePlus, Price = 49.00m, Stock = 40, Description = "Set de 100 de huse mate de culoare albastră, care protejează cărțile de joc de uzură și zgârieturi.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 37, Name = "Huse pentru cărți – Verde", AgeRating = AgeRatingType.ThreePlus, Price = 49.00m, Stock = 40, Description = "Set de 100 de huse mate de culoare verde, care protejează cărțile de joc de uzură și zgârieturi.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 38, Name = "Cards Against Humanity", AgeRating = AgeRatingType.EighteenPlus, Price = 165.00m, Stock = 0, Description = "Joc de petrecere pentru adulți, bazat pe asocieri ireverențioase de cărți și umor negru.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 39, Name = "Warhammer 40,000: Introductory Set", AgeRating = AgeRatingType.TwelvePlus, Price = 329.00m, Stock = 2, Description = "Set introductiv de wargaming cu miniaturi Space Marines și Tyranids, pensulă, vopsele și manual de reguli.", CreatedAt = seedDate, UpdatedAt = seedDate },
            new Product { Id = 40, Name = "Catan: Ediție Aniversară (Retras)", AgeRating = AgeRatingType.SevenPlus, Price = 249.00m, Stock = 0, Description = "Ediție limitată aniversară a jocului Catan, retrasă din ofertă.", CreatedAt = seedDate, UpdatedAt = new DateTime(2026, 11, 10, 0, 0, 0, DateTimeKind.Utc), DeletedAt = new DateTime(2026, 11, 10, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<ProductCategory>().HasData(
            new ProductCategory { ProductId = 1, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 1, CategoryId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },  // Strategy
            new ProductCategory { ProductId = 1, CategoryId = 3, CreatedAt = seedDate, UpdatedAt = seedDate },  // Family

            new ProductCategory { ProductId = 2, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 2, CategoryId = 3, CreatedAt = seedDate, UpdatedAt = seedDate },  // Family
            new ProductCategory { ProductId = 2, CategoryId = 24, CreatedAt = seedDate, UpdatedAt = seedDate }, // Historical

            new ProductCategory { ProductId = 3, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 3, CategoryId = 3, CreatedAt = seedDate, UpdatedAt = seedDate },  // Family

            new ProductCategory { ProductId = 4, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 4, CategoryId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },  // Strategy
            new ProductCategory { ProductId = 4, CategoryId = 19, CreatedAt = seedDate, UpdatedAt = seedDate }, // SciFi

            new ProductCategory { ProductId = 5, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 5, CategoryId = 8, CreatedAt = seedDate, UpdatedAt = seedDate },  // Cooperative
            new ProductCategory { ProductId = 5, CategoryId = 18, CreatedAt = seedDate, UpdatedAt = seedDate }, // Fantasy
            new ProductCategory { ProductId = 5, CategoryId = 23, CreatedAt = seedDate, UpdatedAt = seedDate }, // Adventure

            new ProductCategory { ProductId = 6, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 6, CategoryId = 8, CreatedAt = seedDate, UpdatedAt = seedDate },  // Cooperative

            new ProductCategory { ProductId = 7, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 7, CategoryId = 5, CreatedAt = seedDate, UpdatedAt = seedDate },  // TwoPlayers
            new ProductCategory { ProductId = 7, CategoryId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },  // Strategy
            new ProductCategory { ProductId = 7, CategoryId = 24, CreatedAt = seedDate, UpdatedAt = seedDate }, // Historical

            new ProductCategory { ProductId = 8, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 8, CategoryId = 7, CreatedAt = seedDate, UpdatedAt = seedDate },  // Party

            new ProductCategory { ProductId = 9, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 9, CategoryId = 7, CreatedAt = seedDate, UpdatedAt = seedDate },  // Party
            new ProductCategory { ProductId = 9, CategoryId = 3, CreatedAt = seedDate, UpdatedAt = seedDate },  // Family

            new ProductCategory { ProductId = 10, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 10, CategoryId = 3, CreatedAt = seedDate, UpdatedAt = seedDate },  // Family

            new ProductCategory { ProductId = 11, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 11, CategoryId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },  // Strategy

            new ProductCategory { ProductId = 12, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 12, CategoryId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },  // Strategy
            new ProductCategory { ProductId = 12, CategoryId = 19, CreatedAt = seedDate, UpdatedAt = seedDate }, // SciFi

            new ProductCategory { ProductId = 13, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 13, CategoryId = 1, CreatedAt = seedDate, UpdatedAt = seedDate },  // Strategy
            new ProductCategory { ProductId = 13, CategoryId = 23, CreatedAt = seedDate, UpdatedAt = seedDate }, // Adventure

            new ProductCategory { ProductId = 14, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 14, CategoryId = 20, CreatedAt = seedDate, UpdatedAt = seedDate }, // Horror
            new ProductCategory { ProductId = 14, CategoryId = 21, CreatedAt = seedDate, UpdatedAt = seedDate }, // Mystery
            new ProductCategory { ProductId = 14, CategoryId = 8, CreatedAt = seedDate, UpdatedAt = seedDate },  // Cooperative

            new ProductCategory { ProductId = 15, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 15, CategoryId = 2, CreatedAt = seedDate, UpdatedAt = seedDate },  // CrimeAndMystery
            new ProductCategory { ProductId = 15, CategoryId = 21, CreatedAt = seedDate, UpdatedAt = seedDate }, // Mystery

            new ProductCategory { ProductId = 16, CategoryId = 9, CreatedAt = seedDate, UpdatedAt = seedDate },  // TTRPG
            new ProductCategory { ProductId = 16, CategoryId = 18, CreatedAt = seedDate, UpdatedAt = seedDate }, // Fantasy
            new ProductCategory { ProductId = 16, CategoryId = 23, CreatedAt = seedDate, UpdatedAt = seedDate }, // Adventure

            new ProductCategory { ProductId = 17, CategoryId = 9, CreatedAt = seedDate, UpdatedAt = seedDate },  // TTRPG
            new ProductCategory { ProductId = 17, CategoryId = 18, CreatedAt = seedDate, UpdatedAt = seedDate }, // Fantasy

            new ProductCategory { ProductId = 18, CategoryId = 9, CreatedAt = seedDate, UpdatedAt = seedDate },  // TTRPG
            new ProductCategory { ProductId = 18, CategoryId = 20, CreatedAt = seedDate, UpdatedAt = seedDate }, // Horror
            new ProductCategory { ProductId = 18, CategoryId = 21, CreatedAt = seedDate, UpdatedAt = seedDate }, // Mystery

            new ProductCategory { ProductId = 19, CategoryId = 11, CreatedAt = seedDate, UpdatedAt = seedDate }, // TradingCardGame
            new ProductCategory { ProductId = 19, CategoryId = 18, CreatedAt = seedDate, UpdatedAt = seedDate }, // Fantasy
            new ProductCategory { ProductId = 19, CategoryId = 5, CreatedAt = seedDate, UpdatedAt = seedDate },  // TwoPlayers

            new ProductCategory { ProductId = 20, CategoryId = 14, CreatedAt = seedDate, UpdatedAt = seedDate }, // Accessory
            new ProductCategory { ProductId = 21, CategoryId = 14, CreatedAt = seedDate, UpdatedAt = seedDate }, // Accessory
            new ProductCategory { ProductId = 22, CategoryId = 14, CreatedAt = seedDate, UpdatedAt = seedDate }, // Accessory

            new ProductCategory { ProductId = 24, CategoryId = 9, CreatedAt = seedDate, UpdatedAt = seedDate },  // TTRPG
            new ProductCategory { ProductId = 24, CategoryId = 14, CreatedAt = seedDate, UpdatedAt = seedDate }, // Accessory
            new ProductCategory { ProductId = 25, CategoryId = 9, CreatedAt = seedDate, UpdatedAt = seedDate },  // TTRPG
            new ProductCategory { ProductId = 25, CategoryId = 14, CreatedAt = seedDate, UpdatedAt = seedDate }, // Accessory
            new ProductCategory { ProductId = 26, CategoryId = 9, CreatedAt = seedDate, UpdatedAt = seedDate },  // TTRPG

            new ProductCategory { ProductId = 29, CategoryId = 15, CreatedAt = seedDate, UpdatedAt = seedDate }, // PaintingSupplies
            new ProductCategory { ProductId = 30, CategoryId = 16, CreatedAt = seedDate, UpdatedAt = seedDate }, // Miniatures
            new ProductCategory { ProductId = 30, CategoryId = 18, CreatedAt = seedDate, UpdatedAt = seedDate }, // Fantasy

            new ProductCategory { ProductId = 33, CategoryId = 25, CreatedAt = seedDate, UpdatedAt = seedDate }, // Other
            new ProductCategory { ProductId = 34, CategoryId = 25, CreatedAt = seedDate, UpdatedAt = seedDate }, // Other
            new ProductCategory { ProductId = 35, CategoryId = 25, CreatedAt = seedDate, UpdatedAt = seedDate }, // Other

            new ProductCategory { ProductId = 36, CategoryId = 14, CreatedAt = seedDate, UpdatedAt = seedDate }, // Accessory
            new ProductCategory { ProductId = 37, CategoryId = 14, CreatedAt = seedDate, UpdatedAt = seedDate }, // Accessory

            new ProductCategory { ProductId = 38, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 38, CategoryId = 7, CreatedAt = seedDate, UpdatedAt = seedDate },  // Party

            new ProductCategory { ProductId = 39, CategoryId = 12, CreatedAt = seedDate, UpdatedAt = seedDate }, // Wargame
            new ProductCategory { ProductId = 39, CategoryId = 16, CreatedAt = seedDate, UpdatedAt = seedDate }, // Miniatures
            new ProductCategory { ProductId = 39, CategoryId = 19, CreatedAt = seedDate, UpdatedAt = seedDate }, // SciFi

            new ProductCategory { ProductId = 40, CategoryId = 10, CreatedAt = seedDate, UpdatedAt = seedDate }, // BoardGame
            new ProductCategory { ProductId = 40, CategoryId = 1, CreatedAt = seedDate, UpdatedAt = seedDate }   // Strategy
        );

        modelBuilder.Entity<DeliveryMethod>().HasData(
            new DeliveryMethod
            {
                Id = 1,
                Name = "Curier standard",
                Description = "Livrare la adresă prin curier.",
                EstimatedDelivery = "2-4 zile lucrătoare",
                Price = 15.00m,
                IsActive = true,
                SortOrder = 1,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new DeliveryMethod
            {
                Id = 2,
                Name = "Curier express",
                Description = "Livrare prioritară la adresă prin curier.",
                EstimatedDelivery = "1 zi lucrătoare",
                Price = 25.00m,
                IsActive = true,
                SortOrder = 2,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new DeliveryMethod
            {
                Id = 3,
                Name = "Easybox / Locker",
                Description = "Ridicare non-stop din cel mai apropiat locker automat.",
                EstimatedDelivery = "1-2 zile lucrătoare",
                Price = 12.00m,
                IsActive = true,
                SortOrder = 3,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new DeliveryMethod
            {
                Id = 4,
                Name = "Ridicare din magazin (București)",
                Description = "Ridicare gratuită direct din magazinul Gamer's Keep.",
                EstimatedDelivery = "În aceeași zi (2-4 ore)",
                Price = 0.00m,
                IsActive = true,
                SortOrder = 4,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new DeliveryMethod
            {
                Id = 5,
                Name = "Livrare în aceeași zi (București & Ilfov)",
                Description = "Curier dedicat pentru comenzile plasate până la ora 14:00.",
                EstimatedDelivery = "3-6 ore lucrătoare",
                Price = 35.00m,
                IsActive = true,
                SortOrder = 5,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new DeliveryMethod
            {
                Id = 6,
                Name = "Poșta Română",
                Description = "Livrare economică la oficiul poștal de care aparține adresa.",
                EstimatedDelivery = "4-7 zile lucrătoare",
                Price = 10.00m,
                IsActive = true,
                SortOrder = 6,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new DeliveryMethod
            {
                Id = 7,
                Name = "Curier sâmbăta (Temporar indisponibil)",
                Description = "Livrare specială în weekend, suspendată temporar.",
                EstimatedDelivery = "Sâmbăta",
                Price = 30.00m,
                IsActive = false,
                SortOrder = 7,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new DeliveryMethod
            {
                Id = 8,
                Name = "Curier economic (Retras)",
                Description = "Serviciu de curierat retras din oferta magazinului.",
                EstimatedDelivery = "5-8 zile lucrătoare",
                Price = 9.00m,
                IsActive = false,
                SortOrder = 8,
                CreatedAt = seedDate,
                UpdatedAt = new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc),
                DeletedAt = new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<ProductImage>().HasData(
            new ProductImage { ProductId = 1, ImageUrl = "/img/Catan.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 2, ImageUrl = "/img/Carcassonne.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 3, ImageUrl = "/img/Ticket%20to%20Ride%20Europe.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 4, ImageUrl = "/img/Terraforming%20Mars.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 5, ImageUrl = "/img/Gloomhaven.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 6, ImageUrl = "/img/Pandemic.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 7, ImageUrl = "/img/7%20Wonders%20Duel.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 8, ImageUrl = "/img/Codenames.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 9, ImageUrl = "/img/Dixit.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 10, ImageUrl = "/img/Azul.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 11, ImageUrl = "/img/Wingspan.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 12, ImageUrl = "/img/Scythe.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 13, ImageUrl = "/img/Root.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 14, ImageUrl = "/img/Arkham%20Horror%20The%20Card%20Game.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 15, ImageUrl = "/img/Sherlock%20Holmes%20Consulting%20Detective.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 16, ImageUrl = "/img/Dungeons%20%26%20Dragons%20Player%27s%20Handbook.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 17, ImageUrl = "/img/Dungeons%20%26%20Dragons%20Monster%20Manual.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 18, ImageUrl = "/img/Call%20of%20Cthulhu%20Keeper%20Rulebook.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 19, ImageUrl = "/img/Magic%20The%20Gathering%20-%20Foundations%20Starter%20Kit.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 20, ImageUrl = "/img/Carti Rosii.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 21, ImageUrl = "/img/Tavă de zaruri din catifea.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 22, ImageUrl = "/img/Cutie de depozitare pentru cărți.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 24, ImageUrl = "/img/Set de 7 zaruri poliedrice.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 25, ImageUrl = "/img/Paravan pentru Dungeon Master.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 26, ImageUrl = "/img/Caiete cu fișe de personaj.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 29, ImageUrl = "/img/Set de pensule pentru miniaturi.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 30, ImageUrl = "/img/Miniatură nevopsită Dragon.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 33, ImageUrl = "/img/Cană cu temă de zaruri.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 34, ImageUrl = "/img/Tricou Gamer’s Keep.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 35, ImageUrl = "/img/Poster cu o hartă fantasy.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 36, ImageUrl = "/img/Carti Albastre.jpg", CreatedAt = seedDate, UpdatedAt = seedDate },
            new ProductImage { ProductId = 37, ImageUrl = "/img/Carti Verzi.jpg", CreatedAt = seedDate, UpdatedAt = seedDate }
        );

        modelBuilder.Entity<Address>().HasData(
            new Address
            {
                Id = 1,
                UserId = 1,
                Label = "Acasă",
                FullName = "Alexandru Popescu",
                Phone = "0721111222",
                Street = "Bulevardul Unirii nr. 45, bl. E3, ap. 12",
                City = "București",
                County = "București",
                PostalCode = "030167",
                IsDefault = true,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Address
            {
                Id = 2,
                UserId = 1,
                Label = "Birou",
                FullName = "Alexandru Popescu",
                Phone = "0721111222",
                Street = "Calea Victoriei nr. 120, et. 4",
                City = "București",
                County = "București",
                PostalCode = "010093",
                IsDefault = false,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Address
            {
                Id = 3,
                UserId = 1,
                Label = "Adresă veche",
                FullName = "Alexandru Popescu",
                Phone = "0721111222",
                Street = "Str. Ștefan cel Mare nr. 10",
                City = "București",
                County = "București",
                PostalCode = "020136",
                IsDefault = false,
                CreatedAt = seedDate,
                UpdatedAt = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc),
                DeletedAt = new DateTime(2026, 10, 20, 10, 0, 0, DateTimeKind.Utc)
            },
            new Address
            {
                Id = 4,
                UserId = 2,
                Label = "Acasă",
                FullName = "Maria Ionescu",
                Phone = "0742333444",
                Street = "Str. Memorandumului nr. 18, ap. 6",
                City = "Cluj-Napoca",
                County = "Cluj",
                PostalCode = "400114",
                IsDefault = true,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Address
            {
                Id = 5,
                UserId = 2,
                Label = "Birou",
                FullName = "Maria Ionescu",
                Phone = "0742333444",
                Street = "Calea Turzii nr. 162, clădirea B",
                City = "Cluj-Napoca",
                County = "Cluj",
                PostalCode = "400495",
                IsDefault = false,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Address
            {
                Id = 6,
                UserId = 3,
                Label = null,
                FullName = "Dan Dumitrescu",
                Phone = "0755666777",
                Street = "Bulevardul Revoluției din 1989 nr. 22, ap. 3",
                City = "Timișoara",
                County = "Timiș",
                PostalCode = "300054",
                IsDefault = true,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Address
            {
                Id = 7,
                UserId = 4,
                Label = "Sediu Gamer's Keep",
                FullName = "Admin Master",
                Phone = "0720000100",
                Street = "Str. Lipscani nr. 55",
                City = "București",
                County = "București",
                PostalCode = "030037",
                IsDefault = true,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Address
            {
                Id = 8,
                UserId = 6,
                Label = "Acasă",
                FullName = "Elena Vasilescu",
                Phone = "0733888999",
                Street = "Bulevardul Carol I nr. 11, bl. A2, ap. 9",
                City = "Iași",
                County = "Iași",
                PostalCode = "700506",
                IsDefault = true,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Address
            {
                Id = 9,
                UserId = 7,
                Label = "Acasă",
                FullName = "Vlad Marinescu",
                Phone = "0766123456",
                Street = "Str. Republicii nr. 34, ap. 2",
                City = "Brașov",
                County = "Brașov",
                PostalCode = "500030",
                IsDefault = true,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            },
            new Address
            {
                Id = 10,
                UserId = 8,
                Label = "Părinți",
                FullName = "Ioana Georgescu",
                Phone = "0744987654",
                Street = "Bulevardul Mamaia nr. 88, bl. M4, ap. 15",
                City = "Constanța",
                County = "Constanța",
                PostalCode = "900527",
                IsDefault = true,
                CreatedAt = seedDate,
                UpdatedAt = seedDate
            }
        );

        modelBuilder.Entity<CartEntry>().HasData(
            new CartEntry { UserId = 1, ProductId = 4, Quantity = 1, CreatedAt = new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc) },
            new CartEntry { UserId = 1, ProductId = 20, Quantity = 3, CreatedAt = new DateTime(2026, 12, 3, 10, 5, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 12, 3, 10, 5, 0, DateTimeKind.Utc) },
            new CartEntry { UserId = 2, ProductId = 11, Quantity = 1, CreatedAt = new DateTime(2026, 12, 4, 9, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 12, 4, 9, 0, 0, DateTimeKind.Utc) },
            // Requested quantity (5) exceeds available stock (2) to cover insufficient-stock cart validation
            new CartEntry { UserId = 2, ProductId = 39, Quantity = 5, CreatedAt = new DateTime(2026, 12, 4, 9, 10, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 12, 4, 9, 10, 0, DateTimeKind.Utc) },
            // Out-of-stock product (Stock = 0) in cart to cover stock validation failure
            new CartEntry { UserId = 3, ProductId = 38, Quantity = 1, CreatedAt = new DateTime(2026, 12, 4, 11, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 12, 4, 11, 0, 0, DateTimeKind.Utc) },
            new CartEntry { UserId = 3, ProductId = 24, Quantity = 2, CreatedAt = new DateTime(2026, 12, 4, 11, 5, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 12, 4, 11, 5, 0, DateTimeKind.Utc) },
            new CartEntry { UserId = 6, ProductId = 16, Quantity = 1, CreatedAt = new DateTime(2026, 12, 4, 15, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 12, 4, 15, 0, 0, DateTimeKind.Utc) },
            new CartEntry { UserId = 8, ProductId = 9, Quantity = 2, CreatedAt = new DateTime(2026, 12, 5, 8, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 12, 5, 8, 0, 0, DateTimeKind.Utc) },
            // Soft-deleted product in cart to cover DeletedAt filtering in CartService
            new CartEntry { UserId = 8, ProductId = 40, Quantity = 1, CreatedAt = new DateTime(2026, 11, 5, 8, 0, 0, DateTimeKind.Utc), UpdatedAt = new DateTime(2026, 11, 5, 8, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<WishlistEntry>().HasData(
            new WishlistEntry { UserId = 1, ProductId = 5, CreatedAt = new DateTime(2026, 11, 12, 10, 0, 0, DateTimeKind.Utc) },
            new WishlistEntry { UserId = 1, ProductId = 12, CreatedAt = new DateTime(2026, 11, 14, 12, 0, 0, DateTimeKind.Utc) },
            new WishlistEntry { UserId = 1, ProductId = 38, CreatedAt = new DateTime(2026, 11, 20, 14, 0, 0, DateTimeKind.Utc) },
            new WishlistEntry { UserId = 2, ProductId = 13, CreatedAt = new DateTime(2026, 11, 16, 9, 30, 0, DateTimeKind.Utc) },
            new WishlistEntry { UserId = 2, ProductId = 39, CreatedAt = new DateTime(2026, 11, 22, 16, 0, 0, DateTimeKind.Utc) },
            new WishlistEntry { UserId = 3, ProductId = 14, CreatedAt = new DateTime(2026, 11, 19, 19, 0, 0, DateTimeKind.Utc) },
            new WishlistEntry { UserId = 3, ProductId = 18, CreatedAt = new DateTime(2026, 11, 25, 20, 0, 0, DateTimeKind.Utc) },
            new WishlistEntry { UserId = 6, ProductId = 17, CreatedAt = new DateTime(2026, 11, 28, 11, 0, 0, DateTimeKind.Utc) },
            new WishlistEntry { UserId = 7, ProductId = 15, CreatedAt = new DateTime(2026, 12, 1, 15, 0, 0, DateTimeKind.Utc) },
            new WishlistEntry { UserId = 8, ProductId = 34, CreatedAt = new DateTime(2026, 12, 3, 18, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = 1,
                OrderNumber = "GK-20261110-A1B2C3",
                UserId = 1,
                Status = OrderStatusType.Delivered,
                DeliveryMethodId = 1,
                DeliveryMethodName = "Curier standard",
                DeliveryCost = 15.00m,
                Subtotal = 287.99m,
                Total = 302.99m,
                Currency = "RON",
                ShippingFullName = "Alexandru Popescu",
                ShippingPhone = "0721111222",
                ShippingStreet = "Bulevardul Unirii nr. 45, bl. E3, ap. 12",
                ShippingCity = "București",
                ShippingCounty = "București",
                ShippingPostalCode = "030167",
                StripeCheckoutSessionId = "cs_test_seed_0001",
                StripePaymentIntentId = "pi_test_seed_0001",
                StockDeducted = true,
                PaidAt = new DateTime(2026, 11, 10, 10, 5, 0, DateTimeKind.Utc),
                ShippedAt = new DateTime(2026, 11, 11, 9, 0, 0, DateTimeKind.Utc),
                DeliveredAt = new DateTime(2026, 11, 13, 14, 30, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 13, 14, 30, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 2,
                OrderNumber = "GK-20261114-D4E5F6",
                UserId = 2,
                Status = OrderStatusType.Delivered,
                DeliveryMethodId = 2,
                DeliveryMethodName = "Curier express",
                DeliveryCost = 25.00m,
                Subtotal = 384.99m,
                Total = 409.99m,
                Currency = "RON",
                ShippingFullName = "Maria Ionescu",
                ShippingPhone = "0742333444",
                ShippingStreet = "Str. Memorandumului nr. 18, ap. 6",
                ShippingCity = "Cluj-Napoca",
                ShippingCounty = "Cluj",
                ShippingPostalCode = "400114",
                StripeCheckoutSessionId = "cs_test_seed_0002",
                StripePaymentIntentId = "pi_test_seed_0002",
                StockDeducted = true,
                PaidAt = new DateTime(2026, 11, 14, 15, 23, 0, DateTimeKind.Utc),
                ShippedAt = new DateTime(2026, 11, 14, 17, 0, 0, DateTimeKind.Utc),
                DeliveredAt = new DateTime(2026, 11, 15, 11, 15, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 11, 14, 15, 20, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 15, 11, 15, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 3,
                OrderNumber = "GK-20261118-G7H8J9",
                UserId = 3,
                Status = OrderStatusType.Delivered,
                DeliveryMethodId = 3,
                DeliveryMethodName = "Easybox / Locker",
                DeliveryCost = 12.00m,
                Subtotal = 817.00m,
                Total = 829.00m,
                Currency = "RON",
                ShippingFullName = "Dan Dumitrescu",
                ShippingPhone = "0755666777",
                ShippingStreet = "Bulevardul Revoluției din 1989 nr. 22, ap. 3",
                ShippingCity = "Timișoara",
                ShippingCounty = "Timiș",
                ShippingPostalCode = "300054",
                StripeCheckoutSessionId = "cs_test_seed_0003",
                StripePaymentIntentId = "pi_test_seed_0003",
                StockDeducted = true,
                PaidAt = new DateTime(2026, 11, 18, 9, 12, 0, DateTimeKind.Utc),
                ShippedAt = new DateTime(2026, 11, 18, 16, 0, 0, DateTimeKind.Utc),
                DeliveredAt = new DateTime(2026, 11, 19, 18, 45, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 11, 18, 9, 10, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 19, 18, 45, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 4,
                OrderNumber = "GK-20261121-K2L3M4",
                UserId = 6,
                Status = OrderStatusType.Delivered,
                DeliveryMethodId = 4,
                DeliveryMethodName = "Ridicare din magazin (București)",
                DeliveryCost = 0.00m,
                Subtotal = 348.00m,
                Total = 348.00m,
                Currency = "RON",
                ShippingFullName = "Elena Vasilescu",
                ShippingPhone = "0733888999",
                ShippingStreet = "Bulevardul Carol I nr. 11, bl. A2, ap. 9",
                ShippingCity = "Iași",
                ShippingCounty = "Iași",
                ShippingPostalCode = "700506",
                StripeCheckoutSessionId = "cs_test_seed_0004",
                StripePaymentIntentId = "pi_test_seed_0004",
                StockDeducted = true,
                PaidAt = new DateTime(2026, 11, 21, 12, 4, 0, DateTimeKind.Utc),
                ShippedAt = new DateTime(2026, 11, 21, 14, 0, 0, DateTimeKind.Utc),
                DeliveredAt = new DateTime(2026, 11, 21, 17, 30, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 11, 21, 12, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 21, 17, 30, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 5,
                OrderNumber = "GK-20261125-N5P6Q7",
                UserId = 7,
                Status = OrderStatusType.Delivered,
                DeliveryMethodId = 6,
                DeliveryMethodName = "Poșta Română",
                DeliveryCost = 10.00m,
                Subtotal = 438.99m,
                Total = 448.99m,
                Currency = "RON",
                ShippingFullName = "Vlad Marinescu",
                ShippingPhone = "0766123456",
                ShippingStreet = "Str. Republicii nr. 34, ap. 2",
                ShippingCity = "Brașov",
                ShippingCounty = "Brașov",
                ShippingPostalCode = "500030",
                StripeCheckoutSessionId = "cs_test_seed_0005",
                StripePaymentIntentId = "pi_test_seed_0005",
                StockDeducted = true,
                PaidAt = new DateTime(2026, 11, 25, 18, 35, 0, DateTimeKind.Utc),
                ShippedAt = new DateTime(2026, 11, 26, 10, 0, 0, DateTimeKind.Utc),
                DeliveredAt = new DateTime(2026, 11, 30, 13, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 11, 25, 18, 30, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 30, 13, 0, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 6,
                OrderNumber = "GK-20261128-R8S9T2",
                UserId = 8,
                Status = OrderStatusType.Delivered,
                DeliveryMethodId = 1,
                DeliveryMethodName = "Curier standard",
                DeliveryCost = 15.00m,
                Subtotal = 284.99m,
                Total = 299.99m,
                Currency = "RON",
                ShippingFullName = "Ioana Georgescu",
                ShippingPhone = "0744987654",
                ShippingStreet = "Bulevardul Mamaia nr. 88, bl. M4, ap. 15",
                ShippingCity = "Constanța",
                ShippingCounty = "Constanța",
                ShippingPostalCode = "900527",
                StripeCheckoutSessionId = "cs_test_seed_0006",
                StripePaymentIntentId = "pi_test_seed_0006",
                StockDeducted = true,
                PaidAt = new DateTime(2026, 11, 28, 11, 5, 0, DateTimeKind.Utc),
                ShippedAt = new DateTime(2026, 11, 29, 9, 30, 0, DateTimeKind.Utc),
                DeliveredAt = new DateTime(2026, 12, 1, 16, 20, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 11, 28, 11, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 1, 16, 20, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 7,
                OrderNumber = "GK-20261202-U3V4W5",
                UserId = 1,
                Status = OrderStatusType.Shipped,
                DeliveryMethodId = 5,
                DeliveryMethodName = "Livrare în aceeași zi (București & Ilfov)",
                DeliveryCost = 35.00m,
                Subtotal = 274.00m,
                Total = 309.00m,
                Currency = "RON",
                ShippingFullName = "Alexandru Popescu",
                ShippingPhone = "0721111222",
                ShippingStreet = "Calea Victoriei nr. 120, et. 4",
                ShippingCity = "București",
                ShippingCounty = "București",
                ShippingPostalCode = "010093",
                StripeCheckoutSessionId = "cs_test_seed_0007",
                StripePaymentIntentId = "pi_test_seed_0007",
                StockDeducted = true,
                PaidAt = new DateTime(2026, 12, 2, 8, 34, 0, DateTimeKind.Utc),
                ShippedAt = new DateTime(2026, 12, 2, 11, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 12, 2, 8, 30, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 2, 11, 0, 0, DateTimeKind.Utc)
            },
            new Order
            {
                Id = 8,
                OrderNumber = "GK-20261204-X6Y7Z8",
                UserId = 2,
                Status = OrderStatusType.Paid,
                DeliveryMethodId = 2,
                DeliveryMethodName = "Curier express",
                DeliveryCost = 25.00m,
                Subtotal = 248.90m,
                Total = 273.90m,
                Currency = "RON",
                ShippingFullName = "Maria Ionescu",
                ShippingPhone = "0742333444",
                ShippingStreet = "Calea Turzii nr. 162, clădirea B",
                ShippingCity = "Cluj-Napoca",
                ShippingCounty = "Cluj",
                ShippingPostalCode = "400495",
                StripeCheckoutSessionId = "cs_test_seed_0008",
                StripePaymentIntentId = "pi_test_seed_0008",
                StockDeducted = true,
                PaidAt = new DateTime(2026, 12, 4, 14, 20, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 12, 4, 14, 15, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 4, 14, 20, 0, DateTimeKind.Utc)
            },
            // Admin-confirmed Paid order without Stripe session/intent IDs
            new Order
            {
                Id = 9,
                OrderNumber = "GK-20261205-B2C3D4",
                UserId = 7,
                Status = OrderStatusType.Paid,
                DeliveryMethodId = 1,
                DeliveryMethodName = "Curier standard",
                DeliveryCost = 15.00m,
                Subtotal = 275.00m,
                Total = 290.00m,
                Currency = "RON",
                ShippingFullName = "Vlad Marinescu",
                ShippingPhone = "0766123456",
                ShippingStreet = "Str. Republicii nr. 34, ap. 2",
                ShippingCity = "Brașov",
                ShippingCounty = "Brașov",
                ShippingPostalCode = "500030",
                StripeCheckoutSessionId = null,
                StripePaymentIntentId = null,
                StockDeducted = true,
                PaidAt = new DateTime(2026, 12, 5, 9, 30, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 12, 5, 9, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 5, 9, 30, 0, DateTimeKind.Utc)
            },
            // Unpaid order awaiting payment confirmation
            new Order
            {
                Id = 10,
                OrderNumber = "GK-20261205-E5F6G7",
                UserId = 1,
                Status = OrderStatusType.Unpaid,
                DeliveryMethodId = 3,
                DeliveryMethodName = "Easybox / Locker",
                DeliveryCost = 12.00m,
                Subtotal = 198.50m,
                Total = 210.50m,
                Currency = "RON",
                ShippingFullName = "Alexandru Popescu",
                ShippingPhone = "0721111222",
                ShippingStreet = "Bulevardul Unirii nr. 45, bl. E3, ap. 12",
                ShippingCity = "București",
                ShippingCounty = "București",
                ShippingPostalCode = "030167",
                StripeCheckoutSessionId = "cs_test_seed_0010",
                StripePaymentIntentId = null,
                StockDeducted = false,
                CreatedAt = new DateTime(2026, 12, 5, 11, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 5, 11, 0, 0, DateTimeKind.Utc)
            },
            // Cancelled after payment (refunded, stock restored)
            new Order
            {
                Id = 11,
                OrderNumber = "GK-20261122-H8J9K2",
                UserId = 3,
                Status = OrderStatusType.Cancelled,
                DeliveryMethodId = 1,
                DeliveryMethodName = "Curier standard",
                DeliveryCost = 15.00m,
                Subtotal = 399.00m,
                Total = 414.00m,
                Currency = "RON",
                ShippingFullName = "Dan Dumitrescu",
                ShippingPhone = "0755666777",
                ShippingStreet = "Bulevardul Revoluției din 1989 nr. 22, ap. 3",
                ShippingCity = "Timișoara",
                ShippingCounty = "Timiș",
                ShippingPostalCode = "300054",
                StripeCheckoutSessionId = "cs_test_seed_0011",
                StripePaymentIntentId = "pi_test_seed_0011",
                StockDeducted = false,
                PaidAt = new DateTime(2026, 11, 22, 10, 5, 0, DateTimeKind.Utc),
                CancelledAt = new DateTime(2026, 11, 22, 15, 0, 0, DateTimeKind.Utc),
                RefundedAt = new DateTime(2026, 11, 22, 15, 5, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 11, 22, 10, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 22, 15, 5, 0, DateTimeKind.Utc)
            },
            // Cancelled before payment (no refund needed)
            new Order
            {
                Id = 12,
                OrderNumber = "GK-20261129-M3N4P5",
                UserId = 6,
                Status = OrderStatusType.Cancelled,
                DeliveryMethodId = 1,
                DeliveryMethodName = "Curier standard",
                DeliveryCost = 15.00m,
                Subtotal = 249.00m,
                Total = 264.00m,
                Currency = "RON",
                ShippingFullName = "Elena Vasilescu",
                ShippingPhone = "0733888999",
                ShippingStreet = "Bulevardul Carol I nr. 11, bl. A2, ap. 9",
                ShippingCity = "Iași",
                ShippingCounty = "Iași",
                ShippingPostalCode = "700506",
                StripeCheckoutSessionId = "cs_test_seed_0012",
                StripePaymentIntentId = null,
                StockDeducted = false,
                CancelledAt = new DateTime(2026, 11, 29, 20, 30, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 11, 29, 19, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 29, 20, 30, 0, DateTimeKind.Utc)
            },
            // Historical delivered order for a soft-deleted user, soft-deleted product, and soft-deleted delivery method
            new Order
            {
                Id = 13,
                OrderNumber = "GK-20261108-Q6R7S8",
                UserId = 10,
                Status = OrderStatusType.Delivered,
                DeliveryMethodId = 8,
                DeliveryMethodName = "Curier economic (Retras)",
                DeliveryCost = 9.00m,
                Subtotal = 249.00m,
                Total = 258.00m,
                Currency = "RON",
                ShippingFullName = "Mihai Constantinescu",
                ShippingPhone = "0722555888",
                ShippingStreet = "Str. Independenței nr. 7",
                ShippingCity = "Sibiu",
                ShippingCounty = "Sibiu",
                ShippingPostalCode = "550028",
                StripeCheckoutSessionId = "cs_test_seed_0013",
                StripePaymentIntentId = "pi_test_seed_0013",
                StockDeducted = true,
                PaidAt = new DateTime(2026, 11, 8, 13, 4, 0, DateTimeKind.Utc),
                ShippedAt = new DateTime(2026, 11, 9, 8, 0, 0, DateTimeKind.Utc),
                DeliveredAt = new DateTime(2026, 11, 12, 12, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2026, 11, 8, 13, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 12, 12, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { OrderId = 1, ProductId = 1, ProductName = "Catan", UnitPrice = 189.99m, Quantity = 1 },
            new OrderItem { OrderId = 1, ProductId = 20, ProductName = "Huse pentru cărți – Roșu", UnitPrice = 49.00m, Quantity = 2 },

            new OrderItem { OrderId = 2, ProductId = 1, ProductName = "Catan", UnitPrice = 189.99m, Quantity = 1 },
            new OrderItem { OrderId = 2, ProductId = 10, ProductName = "Azul", UnitPrice = 195.00m, Quantity = 1 },

            new OrderItem { OrderId = 3, ProductId = 5, ProductName = "Gloomhaven", UnitPrice = 699.00m, Quantity = 1 },
            new OrderItem { OrderId = 3, ProductId = 24, ProductName = "Set de 7 zaruri poliedrice", UnitPrice = 59.00m, Quantity = 2 },

            new OrderItem { OrderId = 4, ProductId = 16, ProductName = "Dungeons & Dragons: Player's Handbook", UnitPrice = 229.00m, Quantity = 1 },
            new OrderItem { OrderId = 4, ProductId = 25, ProductName = "Paravan pentru Dungeon Master", UnitPrice = 119.00m, Quantity = 1 },

            new OrderItem { OrderId = 5, ProductId = 4, ProductName = "Terraforming Mars", UnitPrice = 299.99m, Quantity = 1 },
            new OrderItem { OrderId = 5, ProductId = 7, ProductName = "7 Wonders Duel", UnitPrice = 139.00m, Quantity = 1 },

            new OrderItem { OrderId = 6, ProductId = 1, ProductName = "Catan", UnitPrice = 189.99m, Quantity = 1 },
            new OrderItem { OrderId = 6, ProductId = 8, ProductName = "Codenames", UnitPrice = 95.00m, Quantity = 1 },

            new OrderItem { OrderId = 7, ProductId = 3, ProductName = "Ticket to Ride: Europe", UnitPrice = 219.00m, Quantity = 1 },
            new OrderItem { OrderId = 7, ProductId = 33, ProductName = "Cană cu temă de zaruri", UnitPrice = 55.00m, Quantity = 1 },

            new OrderItem { OrderId = 8, ProductId = 6, ProductName = "Pandemic", UnitPrice = 179.90m, Quantity = 1 },
            new OrderItem { OrderId = 8, ProductId = 21, ProductName = "Tavă de zaruri din catifea", UnitPrice = 69.00m, Quantity = 1 },

            new OrderItem { OrderId = 9, ProductId = 11, ProductName = "Wingspan", UnitPrice = 275.00m, Quantity = 1 },

            new OrderItem { OrderId = 10, ProductId = 2, ProductName = "Carcassonne", UnitPrice = 149.50m, Quantity = 1 },
            new OrderItem { OrderId = 10, ProductId = 36, ProductName = "Huse pentru cărți – Albastru", UnitPrice = 49.00m, Quantity = 1 },

            new OrderItem { OrderId = 11, ProductId = 12, ProductName = "Scythe", UnitPrice = 399.00m, Quantity = 1 },

            new OrderItem { OrderId = 12, ProductId = 18, ProductName = "Call of Cthulhu: Keeper Rulebook", UnitPrice = 249.00m, Quantity = 1 },

            new OrderItem { OrderId = 13, ProductId = 40, ProductName = "Catan: Ediție Aniversară (Retras)", UnitPrice = 249.00m, Quantity = 1 }
        );

        modelBuilder.Entity<Review>().HasData(
            new Review
            {
                Id = 1,
                UserId = 1,
                ProductId = 1,
                Rating = 5,
                Body = "Un clasic absolut! A ajuns rapid și cutia a fost impecabil ambalată.",
                IsHidden = false,
                CreatedAt = new DateTime(2026, 11, 14, 10, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 14, 10, 0, 0, DateTimeKind.Utc)
            },
            new Review
            {
                Id = 2,
                UserId = 2,
                ProductId = 1,
                Rating = 4,
                Body = "Foarte distractiv cu prietenii, dar regulamentul putea fi puțin mai clar la început.",
                IsHidden = false,
                CreatedAt = new DateTime(2026, 11, 16, 18, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 16, 18, 0, 0, DateTimeKind.Utc)
            },
            // Star-only review (Body = null)
            new Review
            {
                Id = 3,
                UserId = 8,
                ProductId = 1,
                Rating = 5,
                Body = null,
                IsHidden = false,
                CreatedAt = new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc)
            },
            // Admin-hidden review (excluded from public display and average rating)
            new Review
            {
                Id = 4,
                UserId = 1,
                ProductId = 20,
                Rating = 1,
                Body = "Recenzie ascunsă de administrator pentru testarea moderării.",
                IsHidden = true,
                CreatedAt = new DateTime(2026, 11, 15, 9, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 15, 11, 30, 0, DateTimeKind.Utc)
            },
            new Review
            {
                Id = 5,
                UserId = 2,
                ProductId = 10,
                Rating = 5,
                Body = "Piesele arată superb, iar jocul este ușor de învățat pentru toată familia.",
                IsHidden = false,
                CreatedAt = new DateTime(2026, 11, 17, 14, 20, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 17, 14, 20, 0, DateTimeKind.Utc)
            },
            new Review
            {
                Id = 6,
                UserId = 3,
                ProductId = 5,
                Rating = 5,
                Body = "Cea mai bună campanie cooperativă pe care am jucat-o. Merită fiecare leu!",
                IsHidden = false,
                CreatedAt = new DateTime(2026, 11, 21, 20, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 21, 20, 0, 0, DateTimeKind.Utc)
            },
            new Review
            {
                Id = 7,
                UserId = 3,
                ProductId = 24,
                Rating = 3,
                Body = "Zaruri decente pentru preț, dar săculețul inclus este cam subțire.",
                IsHidden = false,
                CreatedAt = new DateTime(2026, 11, 22, 11, 10, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 22, 11, 10, 0, DateTimeKind.Utc)
            },
            new Review
            {
                Id = 8,
                UserId = 6,
                ProductId = 16,
                Rating = 5,
                Body = "Ediție excelentă, tipar clar și ridicare din magazin fără probleme.",
                IsHidden = false,
                CreatedAt = new DateTime(2026, 11, 23, 16, 45, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 11, 23, 16, 45, 0, DateTimeKind.Utc)
            },
            new Review
            {
                Id = 9,
                UserId = 7,
                ProductId = 4,
                Rating = 4,
                Body = "Strategie profundă și rejucabilitate uriașă, chiar dacă tablele de jucător sunt simple.",
                IsHidden = false,
                CreatedAt = new DateTime(2026, 12, 1, 19, 30, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 1, 19, 30, 0, DateTimeKind.Utc)
            },
            new Review
            {
                Id = 10,
                UserId = 7,
                ProductId = 7,
                Rating = 2,
                Body = "Nu a fost pe gustul nostru, preferăm jocuri cu mai puțin noroc la cărți.",
                IsHidden = false,
                CreatedAt = new DateTime(2026, 12, 2, 10, 15, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 2, 10, 15, 0, DateTimeKind.Utc)
            },
            new Review
            {
                Id = 11,
                UserId = 8,
                ProductId = 8,
                Rating = 4,
                Body = null,
                IsHidden = false,
                CreatedAt = new DateTime(2026, 12, 3, 14, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 12, 3, 14, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<ProcessedStripeEvent>().HasData(
            new ProcessedStripeEvent { EventId = "evt_seed_0001", Type = "checkout.session.completed", ProcessedAt = new DateTime(2026, 11, 10, 10, 5, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0002", Type = "checkout.session.completed", ProcessedAt = new DateTime(2026, 11, 14, 15, 23, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0003", Type = "checkout.session.completed", ProcessedAt = new DateTime(2026, 11, 18, 9, 12, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0004", Type = "checkout.session.completed", ProcessedAt = new DateTime(2026, 11, 21, 12, 4, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0005", Type = "checkout.session.completed", ProcessedAt = new DateTime(2026, 11, 25, 18, 35, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0006", Type = "checkout.session.completed", ProcessedAt = new DateTime(2026, 11, 28, 11, 5, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0007", Type = "checkout.session.completed", ProcessedAt = new DateTime(2026, 12, 2, 8, 34, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0008", Type = "checkout.session.completed", ProcessedAt = new DateTime(2026, 12, 4, 14, 20, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0009", Type = "checkout.session.expired", ProcessedAt = new DateTime(2026, 11, 29, 20, 0, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0010", Type = "payment_intent.payment_failed", ProcessedAt = new DateTime(2026, 12, 5, 11, 5, 0, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0011", Type = "charge.succeeded", ProcessedAt = new DateTime(2026, 12, 4, 14, 20, 5, DateTimeKind.Utc) },
            new ProcessedStripeEvent { EventId = "evt_seed_0012", Type = "checkout.session.completed", ProcessedAt = new DateTime(2026, 11, 8, 13, 4, 0, DateTimeKind.Utc) }
        );
    }
}
