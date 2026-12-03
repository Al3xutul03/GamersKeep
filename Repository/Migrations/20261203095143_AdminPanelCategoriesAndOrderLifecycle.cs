using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Repository.Migrations
{
    /// <inheritdoc />
    public partial class AdminPanelCategoriesAndOrderLifecycle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var isMySql = migrationBuilder.ActiveProvider?.Contains("MySql", StringComparison.OrdinalIgnoreCase) == true;

            // Preserve any custom (non-seeded) categories and product-category assignments across the PK refactor.
            if (isMySql)
            {
                migrationBuilder.Sql("""
                    CREATE TEMPORARY TABLE `__mig_old_categories` AS
                    SELECT
                        CASE `Type`
                            WHEN 'crime-and-mistery' THEN 'crime-and-mystery'
                            WHEN 't-t-r-p-g' THEN 'ttrpg'
                            ELSE `Type`
                        END AS `Slug`,
                        `Description`,
                        `CreatedAt`,
                        `UpdatedAt`,
                        `DeletedAt`
                    FROM `categories`;
                    """);

                migrationBuilder.Sql("""
                    CREATE TEMPORARY TABLE `__mig_old_product_categories` AS
                    SELECT
                        `ProductId`,
                        CASE `CategoryId`
                            WHEN 'crime-and-mistery' THEN 'crime-and-mystery'
                            WHEN 't-t-r-p-g' THEN 'ttrpg'
                            ELSE `CategoryId`
                        END AS `Slug`,
                        `CreatedAt`,
                        `UpdatedAt`,
                        `DeletedAt`
                    FROM `product_categories`;
                    """);
            }

            migrationBuilder.DropTable(name: "product_categories");
            migrationBuilder.DropTable(name: "categories");

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    Id = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Slug = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_categories_Slug",
                table: "categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateTable(
                name: "product_categories",
                columns: table => new
                {
                    ProductId = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    CategoryId = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_categories", x => new { x.ProductId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_product_categories_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_product_categories_products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_product_categories_CategoryId",
                table: "product_categories",
                column: "CategoryId");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveredAt",
                table: "orders",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ShippedAt",
                table: "orders",
                type: "datetime(6)",
                nullable: true);

            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Description", "Name", "Slug", "UpdatedAt" },
                values: new object[,]
                {
                    { 1ul, seedDate, null, "Games focused on tactical planning, resource management, and strategic decision-making.", "Strategy", "strategy", seedDate },
                    { 2ul, seedDate, null, "Investigative games involving deduction, solving crimes, and uncovering secrets.", "Crime & Mystery", "crime-and-mystery", seedDate },
                    { 3ul, seedDate, null, "Accessible and engaging games suitable for players of all ages to enjoy together.", "Family", "family", seedDate },
                    { 4ul, seedDate, null, "Simple, fun, and educational games designed specifically for younger players.", "Children", "children", seedDate },
                    { 5ul, seedDate, null, "Games designed or balanced specifically for head-to-head or cooperative two-player experiences.", "Two Players", "two-players", seedDate },
                    { 6ul, seedDate, null, "Compact and portable games ideal for playing on the go.", "Travel Sized", "travel-sized", seedDate },
                    { 7ul, seedDate, null, "Social, fast-paced games built for larger groups and lively gatherings.", "Party", "party", seedDate },
                    { 8ul, seedDate, null, "Games where players work together as a team against the game itself.", "Cooperative", "cooperative", seedDate },
                    { 9ul, seedDate, null, "Tabletop Role-Playing Games including rulebooks, adventures, and dice.", "TTRPG", "ttrpg", seedDate },
                    { 10ul, seedDate, null, "Classic and modern tabletop board games.", "Board Game", "board-game", seedDate },
                    { 11ul, seedDate, null, "Collectible and trading card games, booster packs, and starter decks.", "Trading Card Game", "trading-card-game", seedDate },
                    { 12ul, seedDate, null, "Tabletop miniature wargaming sets, rules, and army expansions.", "Wargame", "wargame", seedDate },
                    { 13ul, seedDate, null, "Jigsaw puzzles, 3D puzzles, and logic brainteasers.", "Puzzle", "puzzle", seedDate },
                    { 14ul, seedDate, null, "Gaming accessories including card sleeves, playmats, dice towers, and organizers.", "Accessory", "accessory", seedDate },
                    { 15ul, seedDate, null, "Acrylic paints, brushes, primers, and hobby tools for miniature painting.", "Painting Supplies", "painting-supplies", seedDate },
                    { 16ul, seedDate, null, "Unpainted and pre-painted plastic, resin, and metal miniatures.", "Miniatures", "miniatures", seedDate },
                    { 17ul, seedDate, null, "3D tabletop terrain, battle mats, and scenery for RPGs and wargames.", "Terrain", "terrain", seedDate },
                    { 18ul, seedDate, null, "Games set in magical worlds of dragons, dungeons, and mythical creatures.", "Fantasy", "fantasy", seedDate },
                    { 19ul, seedDate, null, "Futuristic games featuring space exploration, cybernetics, and alien civilizations.", "Sci-Fi", "sci-fi", seedDate },
                    { 20ul, seedDate, null, "Suspenseful and dark-themed games of survival, monsters, and the occult.", "Horror", "horror", seedDate },
                    { 21ul, seedDate, null, "Enigmatic games centered around riddles, hidden identities, and suspense.", "Mystery", "mystery", seedDate },
                    { 22ul, seedDate, null, "Games focusing on relationships, dating sim mechanics, and storytelling.", "Romance", "romance", seedDate },
                    { 23ul, seedDate, null, "Exploration-driven games with quests, storytelling, and character progression.", "Adventure", "adventure", seedDate },
                    { 24ul, seedDate, null, "Games inspired by real-world historical eras, battles, and civilizations.", "Historical", "historical", seedDate },
                    { 25ul, seedDate, null, "Miscellaneous tabletop items, novelty gifts, and merchandise.", "Other", "other", seedDate }
                });

            migrationBuilder.InsertData(
                table: "product_categories",
                columns: new[] { "CategoryId", "ProductId", "CreatedAt", "DeletedAt", "UpdatedAt" },
                values: new object[,]
                {
                    { 1ul, 1ul, seedDate, null, seedDate },
                    { 3ul, 1ul, seedDate, null, seedDate },
                    { 10ul, 1ul, seedDate, null, seedDate },
                    { 3ul, 2ul, seedDate, null, seedDate },
                    { 10ul, 2ul, seedDate, null, seedDate },
                    { 24ul, 2ul, seedDate, null, seedDate },
                    { 3ul, 3ul, seedDate, null, seedDate },
                    { 10ul, 3ul, seedDate, null, seedDate },
                    { 1ul, 4ul, seedDate, null, seedDate },
                    { 10ul, 4ul, seedDate, null, seedDate },
                    { 19ul, 4ul, seedDate, null, seedDate },
                    { 8ul, 5ul, seedDate, null, seedDate },
                    { 10ul, 5ul, seedDate, null, seedDate },
                    { 18ul, 5ul, seedDate, null, seedDate },
                    { 23ul, 5ul, seedDate, null, seedDate },
                    { 8ul, 6ul, seedDate, null, seedDate },
                    { 10ul, 6ul, seedDate, null, seedDate },
                    { 1ul, 7ul, seedDate, null, seedDate },
                    { 5ul, 7ul, seedDate, null, seedDate },
                    { 10ul, 7ul, seedDate, null, seedDate },
                    { 24ul, 7ul, seedDate, null, seedDate },
                    { 7ul, 8ul, seedDate, null, seedDate },
                    { 10ul, 8ul, seedDate, null, seedDate },
                    { 3ul, 9ul, seedDate, null, seedDate },
                    { 7ul, 9ul, seedDate, null, seedDate },
                    { 10ul, 9ul, seedDate, null, seedDate },
                    { 3ul, 10ul, seedDate, null, seedDate },
                    { 10ul, 10ul, seedDate, null, seedDate },
                    { 1ul, 11ul, seedDate, null, seedDate },
                    { 10ul, 11ul, seedDate, null, seedDate },
                    { 1ul, 12ul, seedDate, null, seedDate },
                    { 10ul, 12ul, seedDate, null, seedDate },
                    { 19ul, 12ul, seedDate, null, seedDate },
                    { 1ul, 13ul, seedDate, null, seedDate },
                    { 10ul, 13ul, seedDate, null, seedDate },
                    { 23ul, 13ul, seedDate, null, seedDate },
                    { 8ul, 14ul, seedDate, null, seedDate },
                    { 10ul, 14ul, seedDate, null, seedDate },
                    { 20ul, 14ul, seedDate, null, seedDate },
                    { 21ul, 14ul, seedDate, null, seedDate },
                    { 2ul, 15ul, seedDate, null, seedDate },
                    { 10ul, 15ul, seedDate, null, seedDate },
                    { 21ul, 15ul, seedDate, null, seedDate },
                    { 9ul, 16ul, seedDate, null, seedDate },
                    { 18ul, 16ul, seedDate, null, seedDate },
                    { 23ul, 16ul, seedDate, null, seedDate },
                    { 9ul, 17ul, seedDate, null, seedDate },
                    { 18ul, 17ul, seedDate, null, seedDate },
                    { 9ul, 18ul, seedDate, null, seedDate },
                    { 20ul, 18ul, seedDate, null, seedDate },
                    { 21ul, 18ul, seedDate, null, seedDate },
                    { 5ul, 19ul, seedDate, null, seedDate },
                    { 11ul, 19ul, seedDate, null, seedDate },
                    { 18ul, 19ul, seedDate, null, seedDate },
                    { 14ul, 20ul, seedDate, null, seedDate },
                    { 14ul, 21ul, seedDate, null, seedDate },
                    { 14ul, 22ul, seedDate, null, seedDate },
                    { 9ul, 24ul, seedDate, null, seedDate },
                    { 14ul, 24ul, seedDate, null, seedDate },
                    { 9ul, 25ul, seedDate, null, seedDate },
                    { 14ul, 25ul, seedDate, null, seedDate },
                    { 9ul, 26ul, seedDate, null, seedDate },
                    { 15ul, 29ul, seedDate, null, seedDate },
                    { 16ul, 30ul, seedDate, null, seedDate },
                    { 18ul, 30ul, seedDate, null, seedDate },
                    { 25ul, 33ul, seedDate, null, seedDate },
                    { 25ul, 34ul, seedDate, null, seedDate },
                    { 25ul, 35ul, seedDate, null, seedDate },
                    { 14ul, 36ul, seedDate, null, seedDate },
                    { 14ul, 37ul, seedDate, null, seedDate }
                });

            if (isMySql)
            {
                migrationBuilder.Sql("""
                    INSERT IGNORE INTO `categories` (`Name`, `Slug`, `Description`, `CreatedAt`, `UpdatedAt`, `DeletedAt`)
                    SELECT `Slug`, `Slug`, `Description`, `CreatedAt`, `UpdatedAt`, `DeletedAt`
                    FROM `__mig_old_categories`;

                    INSERT IGNORE INTO `product_categories` (`ProductId`, `CategoryId`, `CreatedAt`, `UpdatedAt`, `DeletedAt`)
                    SELECT pc.`ProductId`, c.`Id`, pc.`CreatedAt`, pc.`UpdatedAt`, pc.`DeletedAt`
                    FROM `__mig_old_product_categories` pc
                    INNER JOIN `categories` c ON c.`Slug` = pc.`Slug`
                    INNER JOIN `products` p ON p.`Id` = pc.`ProductId`;

                    DROP TEMPORARY TABLE IF EXISTS `__mig_old_product_categories`;
                    DROP TEMPORARY TABLE IF EXISTS `__mig_old_categories`;
                    """);
            }

            const string newHash = "$2a$11$JgIdZAb7GLlta0dQy2uBYebWQ.hM8CRMZh5Jo4XU.JDc0mYM7VnZq";
            for (ulong uid = 1; uid <= 5; uid++)
            {
                migrationBuilder.UpdateData(
                    table: "users",
                    keyColumn: "Id",
                    keyValue: uid,
                    column: "PasswordHash",
                    value: newHash);
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveredAt",
                table: "orders");

            migrationBuilder.DropColumn(
                name: "ShippedAt",
                table: "orders");

            migrationBuilder.DropTable(name: "product_categories");
            migrationBuilder.DropTable(name: "categories");

            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    Type = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "text", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.Type);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "product_categories",
                columns: table => new
                {
                    ProductId = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    CategoryId = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_categories", x => new { x.ProductId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_product_categories_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "categories",
                        principalColumn: "Type",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_product_categories_products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_product_categories_CategoryId",
                table: "product_categories",
                column: "CategoryId");

            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "Type", "CreatedAt", "DeletedAt", "Description", "UpdatedAt" },
                values: new object[,]
                {
                    { "accessory", seedDate, null, "Gaming accessories including card sleeves, playmats, dice towers, and organizers.", seedDate },
                    { "adventure", seedDate, null, "Exploration-driven games with quests, storytelling, and character progression.", seedDate },
                    { "board-game", seedDate, null, "Classic and modern tabletop board games.", seedDate },
                    { "children", seedDate, null, "Simple, fun, and educational games designed specifically for younger players.", seedDate },
                    { "cooperative", seedDate, null, "Games where players work together as a team against the game itself.", seedDate },
                    { "crime-and-mistery", seedDate, null, "Investigative games involving deduction, solving crimes, and uncovering secrets.", seedDate },
                    { "family", seedDate, null, "Accessible and engaging games suitable for players of all ages to enjoy together.", seedDate },
                    { "fantasy", seedDate, null, "Games set in magical worlds of dragons, dungeons, and mythical creatures.", seedDate },
                    { "historical", seedDate, null, "Games inspired by real-world historical eras, battles, and civilizations.", seedDate },
                    { "horror", seedDate, null, "Suspenseful and dark-themed games of survival, monsters, and the occult.", seedDate },
                    { "miniatures", seedDate, null, "Unpainted and pre-painted plastic, resin, and metal miniatures.", seedDate },
                    { "mystery", seedDate, null, "Enigmatic games centered around riddles, hidden identities, and suspense.", seedDate },
                    { "other", seedDate, null, "Miscellaneous tabletop items, novelty gifts, and merchandise.", seedDate },
                    { "painting-supplies", seedDate, null, "Acrylic paints, brushes, primers, and hobby tools for miniature painting.", seedDate },
                    { "party", seedDate, null, "Social, fast-paced games built for larger groups and lively gatherings.", seedDate },
                    { "puzzle", seedDate, null, "Jigsaw puzzles, 3D puzzles, and logic brainteasers.", seedDate },
                    { "romance", seedDate, null, "Games focusing on relationships, dating sim mechanics, and storytelling.", seedDate },
                    { "sci-fi", seedDate, null, "Futuristic games featuring space exploration, cybernetics, and alien civilizations.", seedDate },
                    { "strategy", seedDate, null, "Games focused on tactical planning, resource management, and strategic decision-making.", seedDate },
                    { "t-t-r-p-g", seedDate, null, "Tabletop Role-Playing Games including rulebooks, adventures, and dice.", seedDate },
                    { "terrain", seedDate, null, "3D tabletop terrain, battle mats, and scenery for RPGs and wargames.", seedDate },
                    { "trading-card-game", seedDate, null, "Collectible and trading card games, booster packs, and starter decks.", seedDate },
                    { "travel-sized", seedDate, null, "Compact and portable games ideal for playing on the go.", seedDate },
                    { "two-players", seedDate, null, "Games designed or balanced specifically for head-to-head or cooperative two-player experiences.", seedDate },
                    { "wargame", seedDate, null, "Tabletop miniature wargaming sets, rules, and army expansions.", seedDate }
                });

            migrationBuilder.InsertData(
                table: "product_categories",
                columns: new[] { "CategoryId", "ProductId", "CreatedAt", "DeletedAt", "UpdatedAt" },
                values: new object[,]
                {
                    { "board-game", 1ul, seedDate, null, seedDate },
                    { "family", 1ul, seedDate, null, seedDate },
                    { "strategy", 1ul, seedDate, null, seedDate },
                    { "board-game", 2ul, seedDate, null, seedDate },
                    { "family", 2ul, seedDate, null, seedDate },
                    { "historical", 2ul, seedDate, null, seedDate },
                    { "board-game", 3ul, seedDate, null, seedDate },
                    { "family", 3ul, seedDate, null, seedDate },
                    { "board-game", 4ul, seedDate, null, seedDate },
                    { "sci-fi", 4ul, seedDate, null, seedDate },
                    { "strategy", 4ul, seedDate, null, seedDate },
                    { "adventure", 5ul, seedDate, null, seedDate },
                    { "board-game", 5ul, seedDate, null, seedDate },
                    { "cooperative", 5ul, seedDate, null, seedDate },
                    { "fantasy", 5ul, seedDate, null, seedDate },
                    { "board-game", 6ul, seedDate, null, seedDate },
                    { "cooperative", 6ul, seedDate, null, seedDate },
                    { "board-game", 7ul, seedDate, null, seedDate },
                    { "historical", 7ul, seedDate, null, seedDate },
                    { "strategy", 7ul, seedDate, null, seedDate },
                    { "two-players", 7ul, seedDate, null, seedDate },
                    { "board-game", 8ul, seedDate, null, seedDate },
                    { "party", 8ul, seedDate, null, seedDate },
                    { "board-game", 9ul, seedDate, null, seedDate },
                    { "family", 9ul, seedDate, null, seedDate },
                    { "party", 9ul, seedDate, null, seedDate },
                    { "board-game", 10ul, seedDate, null, seedDate },
                    { "family", 10ul, seedDate, null, seedDate },
                    { "board-game", 11ul, seedDate, null, seedDate },
                    { "strategy", 11ul, seedDate, null, seedDate },
                    { "board-game", 12ul, seedDate, null, seedDate },
                    { "sci-fi", 12ul, seedDate, null, seedDate },
                    { "strategy", 12ul, seedDate, null, seedDate },
                    { "adventure", 13ul, seedDate, null, seedDate },
                    { "board-game", 13ul, seedDate, null, seedDate },
                    { "strategy", 13ul, seedDate, null, seedDate },
                    { "board-game", 14ul, seedDate, null, seedDate },
                    { "cooperative", 14ul, seedDate, null, seedDate },
                    { "horror", 14ul, seedDate, null, seedDate },
                    { "mystery", 14ul, seedDate, null, seedDate },
                    { "board-game", 15ul, seedDate, null, seedDate },
                    { "crime-and-mistery", 15ul, seedDate, null, seedDate },
                    { "mystery", 15ul, seedDate, null, seedDate },
                    { "adventure", 16ul, seedDate, null, seedDate },
                    { "fantasy", 16ul, seedDate, null, seedDate },
                    { "t-t-r-p-g", 16ul, seedDate, null, seedDate },
                    { "fantasy", 17ul, seedDate, null, seedDate },
                    { "t-t-r-p-g", 17ul, seedDate, null, seedDate },
                    { "horror", 18ul, seedDate, null, seedDate },
                    { "mystery", 18ul, seedDate, null, seedDate },
                    { "t-t-r-p-g", 18ul, seedDate, null, seedDate },
                    { "fantasy", 19ul, seedDate, null, seedDate },
                    { "trading-card-game", 19ul, seedDate, null, seedDate },
                    { "two-players", 19ul, seedDate, null, seedDate },
                    { "accessory", 20ul, seedDate, null, seedDate },
                    { "accessory", 21ul, seedDate, null, seedDate },
                    { "accessory", 22ul, seedDate, null, seedDate },
                    { "accessory", 24ul, seedDate, null, seedDate },
                    { "t-t-r-p-g", 24ul, seedDate, null, seedDate },
                    { "accessory", 25ul, seedDate, null, seedDate },
                    { "t-t-r-p-g", 25ul, seedDate, null, seedDate },
                    { "t-t-r-p-g", 26ul, seedDate, null, seedDate },
                    { "painting-supplies", 29ul, seedDate, null, seedDate },
                    { "fantasy", 30ul, seedDate, null, seedDate },
                    { "miniatures", 30ul, seedDate, null, seedDate },
                    { "other", 33ul, seedDate, null, seedDate },
                    { "other", 34ul, seedDate, null, seedDate },
                    { "other", 35ul, seedDate, null, seedDate },
                    { "accessory", 36ul, seedDate, null, seedDate },
                    { "accessory", 37ul, seedDate, null, seedDate }
                });

            const string oldHash = "$2a$11$K7Tq1Z9z8mJ9V6Q7X5R8uO1Y3W2E4R6T8Y0U2I4O6P8A0S2D4F6G8";
            for (ulong uid = 1; uid <= 5; uid++)
            {
                migrationBuilder.UpdateData(
                    table: "users",
                    keyColumn: "Id",
                    keyValue: uid,
                    column: "PasswordHash",
                    value: oldHash);
            }
        }
    }
}
