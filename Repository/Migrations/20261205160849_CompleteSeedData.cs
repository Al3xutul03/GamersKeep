using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Repository.Migrations
{
    /// <inheritdoc />
    public partial class CompleteSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "addresses",
                columns: new[] { "Id", "City", "County", "CreatedAt", "DeletedAt", "FullName", "IsDefault", "Label", "Phone", "PostalCode", "Street", "UpdatedAt", "UserId" },
                values: new object[] { 1ul, "București", "București", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Alexandru Popescu", true, "Acasă", "0721111222", "030167", "Bulevardul Unirii nr. 45, bl. E3, ap. 12", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1ul });

            migrationBuilder.InsertData(
                table: "addresses",
                columns: new[] { "Id", "City", "County", "CreatedAt", "DeletedAt", "FullName", "Label", "Phone", "PostalCode", "Street", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 2ul, "București", "București", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Alexandru Popescu", "Birou", "0721111222", "010093", "Calea Victoriei nr. 120, et. 4", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1ul },
                    { 3ul, "București", "București", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 20, 10, 0, 0, 0, DateTimeKind.Utc), "Alexandru Popescu", "Adresă veche", "0721111222", "020136", "Str. Ștefan cel Mare nr. 10", new DateTime(2026, 10, 20, 10, 0, 0, 0, DateTimeKind.Utc), 1ul }
                });

            migrationBuilder.InsertData(
                table: "addresses",
                columns: new[] { "Id", "City", "County", "CreatedAt", "DeletedAt", "FullName", "IsDefault", "Label", "Phone", "PostalCode", "Street", "UpdatedAt", "UserId" },
                values: new object[] { 4ul, "Cluj-Napoca", "Cluj", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Maria Ionescu", true, "Acasă", "0742333444", "400114", "Str. Memorandumului nr. 18, ap. 6", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2ul });

            migrationBuilder.InsertData(
                table: "addresses",
                columns: new[] { "Id", "City", "County", "CreatedAt", "DeletedAt", "FullName", "Label", "Phone", "PostalCode", "Street", "UpdatedAt", "UserId" },
                values: new object[] { 5ul, "Cluj-Napoca", "Cluj", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Maria Ionescu", "Birou", "0742333444", "400495", "Calea Turzii nr. 162, clădirea B", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2ul });

            migrationBuilder.InsertData(
                table: "addresses",
                columns: new[] { "Id", "City", "County", "CreatedAt", "DeletedAt", "FullName", "IsDefault", "Label", "Phone", "PostalCode", "Street", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 6ul, "Timișoara", "Timiș", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Dan Dumitrescu", true, null, "0755666777", "300054", "Bulevardul Revoluției din 1989 nr. 22, ap. 3", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3ul },
                    { 7ul, "București", "București", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Admin Master", true, "Sediu Gamer's Keep", "0720000100", "030037", "Str. Lipscani nr. 55", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4ul }
                });

            migrationBuilder.InsertData(
                table: "cart_entries",
                columns: new[] { "ProductId", "UserId", "CreatedAt", "DeletedAt", "Quantity", "UpdatedAt" },
                values: new object[,]
                {
                    { 4ul, 1ul, new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, 1u, new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 20ul, 1ul, new DateTime(2026, 12, 3, 10, 5, 0, 0, DateTimeKind.Utc), null, 3u, new DateTime(2026, 12, 3, 10, 5, 0, 0, DateTimeKind.Utc) },
                    { 11ul, 2ul, new DateTime(2026, 12, 4, 9, 0, 0, 0, DateTimeKind.Utc), null, 1u, new DateTime(2026, 12, 4, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 24ul, 3ul, new DateTime(2026, 12, 4, 11, 5, 0, 0, DateTimeKind.Utc), null, 2u, new DateTime(2026, 12, 4, 11, 5, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Description", "Name", "Slug", "UpdatedAt" },
                values: new object[] { 26ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Categorie arhivată pentru campanii promoționale încheiate.", "Promoții Sezoniere (Arhivat)", "promotii-sezoniere-arhivat", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "delivery_methods",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Description", "EstimatedDelivery", "IsActive", "Name", "Price", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { 3ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Ridicare non-stop din cel mai apropiat locker automat.", "1-2 zile lucrătoare", true, "Easybox / Locker", 12.00m, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Ridicare gratuită direct din magazinul Gamer's Keep.", "În aceeași zi (2-4 ore)", true, "Ridicare din magazin (București)", 0.00m, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Curier dedicat pentru comenzile plasate până la ora 14:00.", "3-6 ore lucrătoare", true, "Livrare în aceeași zi (București & Ilfov)", 35.00m, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Livrare economică la oficiul poștal de care aparține adresa.", "4-7 zile lucrătoare", true, "Poșta Română", 10.00m, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "delivery_methods",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Description", "EstimatedDelivery", "Name", "Price", "SortOrder", "UpdatedAt" },
                values: new object[,]
                {
                    { 7ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Livrare specială în weekend, suspendată temporar.", "Sâmbăta", "Curier sâmbăta (Temporar indisponibil)", 30.00m, 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Serviciu de curierat retras din oferta magazinului.", "5-8 zile lucrătoare", "Curier economic (Retras)", 9.00m, 8, new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "Id", "CancelledAt", "CreatedAt", "Currency", "DeliveredAt", "DeliveryCost", "DeliveryMethodId", "DeliveryMethodName", "OrderNumber", "PaidAt", "RefundedAt", "ShippedAt", "ShippingCity", "ShippingCounty", "ShippingFullName", "ShippingPhone", "ShippingPostalCode", "ShippingStreet", "Status", "StockDeducted", "StripeCheckoutSessionId", "StripePaymentIntentId", "Subtotal", "Total", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1ul, null, new DateTime(2026, 11, 10, 10, 0, 0, 0, DateTimeKind.Utc), "RON", new DateTime(2026, 11, 13, 14, 30, 0, 0, DateTimeKind.Utc), 15.00m, 1ul, "Curier standard", "GK-20261110-A1B2C3", new DateTime(2026, 11, 10, 10, 5, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 11, 11, 9, 0, 0, 0, DateTimeKind.Utc), "București", "București", "Alexandru Popescu", "0721111222", "030167", "Bulevardul Unirii nr. 45, bl. E3, ap. 12", "delivered", true, "cs_test_seed_0001", "pi_test_seed_0001", 287.99m, 302.99m, new DateTime(2026, 11, 13, 14, 30, 0, 0, DateTimeKind.Utc), 1ul },
                    { 2ul, null, new DateTime(2026, 11, 14, 15, 20, 0, 0, DateTimeKind.Utc), "RON", new DateTime(2026, 11, 15, 11, 15, 0, 0, DateTimeKind.Utc), 25.00m, 2ul, "Curier express", "GK-20261114-D4E5F6", new DateTime(2026, 11, 14, 15, 23, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 11, 14, 17, 0, 0, 0, DateTimeKind.Utc), "Cluj-Napoca", "Cluj", "Maria Ionescu", "0742333444", "400114", "Str. Memorandumului nr. 18, ap. 6", "delivered", true, "cs_test_seed_0002", "pi_test_seed_0002", 384.99m, 409.99m, new DateTime(2026, 11, 15, 11, 15, 0, 0, DateTimeKind.Utc), 2ul },
                    { 8ul, null, new DateTime(2026, 12, 4, 14, 15, 0, 0, DateTimeKind.Utc), "RON", null, 25.00m, 2ul, "Curier express", "GK-20261204-X6Y7Z8", new DateTime(2026, 12, 4, 14, 20, 0, 0, DateTimeKind.Utc), null, null, "Cluj-Napoca", "Cluj", "Maria Ionescu", "0742333444", "400495", "Calea Turzii nr. 162, clădirea B", "paid", true, "cs_test_seed_0008", "pi_test_seed_0008", 248.90m, 273.90m, new DateTime(2026, 12, 4, 14, 20, 0, 0, DateTimeKind.Utc), 2ul }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "Id", "CancelledAt", "CreatedAt", "Currency", "DeliveredAt", "DeliveryCost", "DeliveryMethodId", "DeliveryMethodName", "OrderNumber", "PaidAt", "RefundedAt", "ShippedAt", "ShippingCity", "ShippingCounty", "ShippingFullName", "ShippingPhone", "ShippingPostalCode", "ShippingStreet", "Status", "StripeCheckoutSessionId", "StripePaymentIntentId", "Subtotal", "Total", "UpdatedAt", "UserId" },
                values: new object[] { 11ul, new DateTime(2026, 11, 22, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), "RON", null, 15.00m, 1ul, "Curier standard", "GK-20261122-H8J9K2", new DateTime(2026, 11, 22, 10, 5, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 22, 15, 5, 0, 0, DateTimeKind.Utc), null, "Timișoara", "Timiș", "Dan Dumitrescu", "0755666777", "300054", "Bulevardul Revoluției din 1989 nr. 22, ap. 3", "cancelled", "cs_test_seed_0011", "pi_test_seed_0011", 399.00m, 414.00m, new DateTime(2026, 11, 22, 15, 5, 0, 0, DateTimeKind.Utc), 3ul });

            migrationBuilder.InsertData(
                table: "processed_stripe_events",
                columns: new[] { "EventId", "ProcessedAt", "Type" },
                values: new object[,]
                {
                    { "evt_seed_0001", new DateTime(2026, 11, 10, 10, 5, 0, 0, DateTimeKind.Utc), "checkout.session.completed" },
                    { "evt_seed_0002", new DateTime(2026, 11, 14, 15, 23, 0, 0, DateTimeKind.Utc), "checkout.session.completed" },
                    { "evt_seed_0003", new DateTime(2026, 11, 18, 9, 12, 0, 0, DateTimeKind.Utc), "checkout.session.completed" },
                    { "evt_seed_0004", new DateTime(2026, 11, 21, 12, 4, 0, 0, DateTimeKind.Utc), "checkout.session.completed" },
                    { "evt_seed_0005", new DateTime(2026, 11, 25, 18, 35, 0, 0, DateTimeKind.Utc), "checkout.session.completed" },
                    { "evt_seed_0006", new DateTime(2026, 11, 28, 11, 5, 0, 0, DateTimeKind.Utc), "checkout.session.completed" },
                    { "evt_seed_0007", new DateTime(2026, 12, 2, 8, 34, 0, 0, DateTimeKind.Utc), "checkout.session.completed" },
                    { "evt_seed_0008", new DateTime(2026, 12, 4, 14, 20, 0, 0, DateTimeKind.Utc), "checkout.session.completed" },
                    { "evt_seed_0009", new DateTime(2026, 11, 29, 20, 0, 0, 0, DateTimeKind.Utc), "checkout.session.expired" },
                    { "evt_seed_0010", new DateTime(2026, 12, 5, 11, 5, 0, 0, DateTimeKind.Utc), "payment_intent.payment_failed" },
                    { "evt_seed_0011", new DateTime(2026, 12, 4, 14, 20, 5, 0, DateTimeKind.Utc), "charge.succeeded" },
                    { "evt_seed_0012", new DateTime(2026, 11, 8, 13, 4, 0, 0, DateTimeKind.Utc), "checkout.session.completed" }
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "Id", "AgeRating", "CreatedAt", "DeletedAt", "Description", "Name", "Price", "Stock", "UpdatedAt" },
                values: new object[,]
                {
                    { 38ul, "eighteen-plus", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Joc de petrecere pentru adulți, bazat pe asocieri ireverențioase de cărți și umor negru.", "Cards Against Humanity", 165.00m, 0u, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 39ul, "twelve-plus", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Set introductiv de wargaming cu miniaturi Space Marines și Tyranids, pensulă, vopsele și manual de reguli.", "Warhammer 40,000: Introductory Set", 329.00m, 2u, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 40ul, "seven-plus", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Ediție limitată aniversară a jocului Catan, retrasă din ofertă.", "Catan: Ediție Aniversară (Retras)", 249.00m, 0u, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "reviews",
                columns: new[] { "Id", "Body", "CreatedAt", "ProductId", "Rating", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1ul, "Un clasic absolut! A ajuns rapid și cutia a fost impecabil ambalată.", new DateTime(2026, 11, 14, 10, 0, 0, 0, DateTimeKind.Utc), 1ul, 5, new DateTime(2026, 11, 14, 10, 0, 0, 0, DateTimeKind.Utc), 1ul },
                    { 2ul, "Foarte distractiv cu prietenii, dar regulamentul putea fi puțin mai clar la început.", new DateTime(2026, 11, 16, 18, 0, 0, 0, DateTimeKind.Utc), 1ul, 4, new DateTime(2026, 11, 16, 18, 0, 0, 0, DateTimeKind.Utc), 2ul }
                });

            migrationBuilder.InsertData(
                table: "reviews",
                columns: new[] { "Id", "Body", "CreatedAt", "IsHidden", "ProductId", "Rating", "UpdatedAt", "UserId" },
                values: new object[] { 4ul, "Recenzie ascunsă de administrator pentru testarea moderării.", new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Utc), true, 20ul, 1, new DateTime(2026, 11, 15, 11, 30, 0, 0, DateTimeKind.Utc), 1ul });

            migrationBuilder.InsertData(
                table: "reviews",
                columns: new[] { "Id", "Body", "CreatedAt", "ProductId", "Rating", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 5ul, "Piesele arată superb, iar jocul este ușor de învățat pentru toată familia.", new DateTime(2026, 11, 17, 14, 20, 0, 0, DateTimeKind.Utc), 10ul, 5, new DateTime(2026, 11, 17, 14, 20, 0, 0, DateTimeKind.Utc), 2ul },
                    { 6ul, "Cea mai bună campanie cooperativă pe care am jucat-o. Merită fiecare leu!", new DateTime(2026, 11, 21, 20, 0, 0, 0, DateTimeKind.Utc), 5ul, 5, new DateTime(2026, 11, 21, 20, 0, 0, 0, DateTimeKind.Utc), 3ul },
                    { 7ul, "Zaruri decente pentru preț, dar săculețul inclus este cam subțire.", new DateTime(2026, 11, 22, 11, 10, 0, 0, DateTimeKind.Utc), 24ul, 3, new DateTime(2026, 11, 22, 11, 10, 0, 0, DateTimeKind.Utc), 3ul }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "Id", "CreatedAt", "DeletedAt", "Email", "Name", "PasswordHash", "RefreshToken", "RefreshTokenExpiryTime", "Settings", "UpdatedAt" },
                values: new object[,]
                {
                    { 6ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "elena@gamerskeep.com", "ElenaRPG", "$2a$11$JgIdZAb7GLlta0dQy2uBYebWQ.hM8CRMZh5Jo4XU.JDc0mYM7VnZq", "seed-refresh-token-active-elena-001", new DateTime(2026, 12, 31, 23, 59, 59, 0, DateTimeKind.Utc), "{}", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "vlad@gamerskeep.com", "VladStrategist", "$2a$11$JgIdZAb7GLlta0dQy2uBYebWQ.hM8CRMZh5Jo4XU.JDc0mYM7VnZq", "seed-refresh-token-expired-vlad-002", new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "{}", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ioana@gamerskeep.com", "IoanaMeeple", "$2a$11$JgIdZAb7GLlta0dQy2uBYebWQ.hM8CRMZh5Jo4XU.JDc0mYM7VnZq", null, null, "{}", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9ul, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "andrei@gamerskeep.com", "AndreiNewbie", "$2a$11$JgIdZAb7GLlta0dQy2uBYebWQ.hM8CRMZh5Jo4XU.JDc0mYM7VnZq", null, null, "{}", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 10ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), "mihai.deleted@gamerskeep.com", "MihaiInactive", "$2a$11$JgIdZAb7GLlta0dQy2uBYebWQ.hM8CRMZh5Jo4XU.JDc0mYM7VnZq", null, null, "{}", new DateTime(2026, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "wishlist_entries",
                columns: new[] { "ProductId", "UserId", "CreatedAt" },
                values: new object[,]
                {
                    { 5ul, 1ul, new DateTime(2026, 11, 12, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 12ul, 1ul, new DateTime(2026, 11, 14, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { 13ul, 2ul, new DateTime(2026, 11, 16, 9, 30, 0, 0, DateTimeKind.Utc) },
                    { 14ul, 3ul, new DateTime(2026, 11, 19, 19, 0, 0, 0, DateTimeKind.Utc) },
                    { 18ul, 3ul, new DateTime(2026, 11, 25, 20, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "addresses",
                columns: new[] { "Id", "City", "County", "CreatedAt", "DeletedAt", "FullName", "IsDefault", "Label", "Phone", "PostalCode", "Street", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 8ul, "Iași", "Iași", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Elena Vasilescu", true, "Acasă", "0733888999", "700506", "Bulevardul Carol I nr. 11, bl. A2, ap. 9", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 6ul },
                    { 9ul, "Brașov", "Brașov", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Vlad Marinescu", true, "Acasă", "0766123456", "500030", "Str. Republicii nr. 34, ap. 2", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 7ul },
                    { 10ul, "Constanța", "Constanța", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Ioana Georgescu", true, "Părinți", "0744987654", "900527", "Bulevardul Mamaia nr. 88, bl. M4, ap. 15", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 8ul }
                });

            migrationBuilder.InsertData(
                table: "cart_entries",
                columns: new[] { "ProductId", "UserId", "CreatedAt", "DeletedAt", "Quantity", "UpdatedAt" },
                values: new object[,]
                {
                    { 39ul, 2ul, new DateTime(2026, 12, 4, 9, 10, 0, 0, DateTimeKind.Utc), null, 5u, new DateTime(2026, 12, 4, 9, 10, 0, 0, DateTimeKind.Utc) },
                    { 38ul, 3ul, new DateTime(2026, 12, 4, 11, 0, 0, 0, DateTimeKind.Utc), null, 1u, new DateTime(2026, 12, 4, 11, 0, 0, 0, DateTimeKind.Utc) },
                    { 16ul, 6ul, new DateTime(2026, 12, 4, 15, 0, 0, 0, DateTimeKind.Utc), null, 1u, new DateTime(2026, 12, 4, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 9ul, 8ul, new DateTime(2026, 12, 5, 8, 0, 0, 0, DateTimeKind.Utc), null, 2u, new DateTime(2026, 12, 5, 8, 0, 0, 0, DateTimeKind.Utc) },
                    { 40ul, 8ul, new DateTime(2026, 11, 5, 8, 0, 0, 0, DateTimeKind.Utc), null, 1u, new DateTime(2026, 11, 5, 8, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "order_items",
                columns: new[] { "OrderId", "ProductId", "ProductName", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1ul, 1ul, "Catan", 1u, 189.99m },
                    { 1ul, 20ul, "Huse pentru cărți – Roșu", 2u, 49.00m },
                    { 2ul, 1ul, "Catan", 1u, 189.99m },
                    { 2ul, 10ul, "Azul", 1u, 195.00m },
                    { 8ul, 6ul, "Pandemic", 1u, 179.90m },
                    { 8ul, 21ul, "Tavă de zaruri din catifea", 1u, 69.00m },
                    { 11ul, 12ul, "Scythe", 1u, 399.00m }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "Id", "CancelledAt", "CreatedAt", "Currency", "DeliveredAt", "DeliveryCost", "DeliveryMethodId", "DeliveryMethodName", "OrderNumber", "PaidAt", "RefundedAt", "ShippedAt", "ShippingCity", "ShippingCounty", "ShippingFullName", "ShippingPhone", "ShippingPostalCode", "ShippingStreet", "Status", "StockDeducted", "StripeCheckoutSessionId", "StripePaymentIntentId", "Subtotal", "Total", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 3ul, null, new DateTime(2026, 11, 18, 9, 10, 0, 0, DateTimeKind.Utc), "RON", new DateTime(2026, 11, 19, 18, 45, 0, 0, DateTimeKind.Utc), 12.00m, 3ul, "Easybox / Locker", "GK-20261118-G7H8J9", new DateTime(2026, 11, 18, 9, 12, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 11, 18, 16, 0, 0, 0, DateTimeKind.Utc), "Timișoara", "Timiș", "Dan Dumitrescu", "0755666777", "300054", "Bulevardul Revoluției din 1989 nr. 22, ap. 3", "delivered", true, "cs_test_seed_0003", "pi_test_seed_0003", 817.00m, 829.00m, new DateTime(2026, 11, 19, 18, 45, 0, 0, DateTimeKind.Utc), 3ul },
                    { 4ul, null, new DateTime(2026, 11, 21, 12, 0, 0, 0, DateTimeKind.Utc), "RON", new DateTime(2026, 11, 21, 17, 30, 0, 0, DateTimeKind.Utc), 0.00m, 4ul, "Ridicare din magazin (București)", "GK-20261121-K2L3M4", new DateTime(2026, 11, 21, 12, 4, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 11, 21, 14, 0, 0, 0, DateTimeKind.Utc), "Iași", "Iași", "Elena Vasilescu", "0733888999", "700506", "Bulevardul Carol I nr. 11, bl. A2, ap. 9", "delivered", true, "cs_test_seed_0004", "pi_test_seed_0004", 348.00m, 348.00m, new DateTime(2026, 11, 21, 17, 30, 0, 0, DateTimeKind.Utc), 6ul },
                    { 5ul, null, new DateTime(2026, 11, 25, 18, 30, 0, 0, DateTimeKind.Utc), "RON", new DateTime(2026, 11, 30, 13, 0, 0, 0, DateTimeKind.Utc), 10.00m, 6ul, "Poșta Română", "GK-20261125-N5P6Q7", new DateTime(2026, 11, 25, 18, 35, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), "Brașov", "Brașov", "Vlad Marinescu", "0766123456", "500030", "Str. Republicii nr. 34, ap. 2", "delivered", true, "cs_test_seed_0005", "pi_test_seed_0005", 438.99m, 448.99m, new DateTime(2026, 11, 30, 13, 0, 0, 0, DateTimeKind.Utc), 7ul },
                    { 6ul, null, new DateTime(2026, 11, 28, 11, 0, 0, 0, DateTimeKind.Utc), "RON", new DateTime(2026, 12, 1, 16, 20, 0, 0, DateTimeKind.Utc), 15.00m, 1ul, "Curier standard", "GK-20261128-R8S9T2", new DateTime(2026, 11, 28, 11, 5, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 11, 29, 9, 30, 0, 0, DateTimeKind.Utc), "Constanța", "Constanța", "Ioana Georgescu", "0744987654", "900527", "Bulevardul Mamaia nr. 88, bl. M4, ap. 15", "delivered", true, "cs_test_seed_0006", "pi_test_seed_0006", 284.99m, 299.99m, new DateTime(2026, 12, 1, 16, 20, 0, 0, DateTimeKind.Utc), 8ul },
                    { 7ul, null, new DateTime(2026, 12, 2, 8, 30, 0, 0, DateTimeKind.Utc), "RON", null, 35.00m, 5ul, "Livrare în aceeași zi (București & Ilfov)", "GK-20261202-U3V4W5", new DateTime(2026, 12, 2, 8, 34, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 12, 2, 11, 0, 0, 0, DateTimeKind.Utc), "București", "București", "Alexandru Popescu", "0721111222", "010093", "Calea Victoriei nr. 120, et. 4", "shipped", true, "cs_test_seed_0007", "pi_test_seed_0007", 274.00m, 309.00m, new DateTime(2026, 12, 2, 11, 0, 0, 0, DateTimeKind.Utc), 1ul },
                    { 9ul, null, new DateTime(2026, 12, 5, 9, 0, 0, 0, DateTimeKind.Utc), "RON", null, 15.00m, 1ul, "Curier standard", "GK-20261205-B2C3D4", new DateTime(2026, 12, 5, 9, 30, 0, 0, DateTimeKind.Utc), null, null, "Brașov", "Brașov", "Vlad Marinescu", "0766123456", "500030", "Str. Republicii nr. 34, ap. 2", "paid", true, null, null, 275.00m, 290.00m, new DateTime(2026, 12, 5, 9, 30, 0, 0, DateTimeKind.Utc), 7ul }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "Id", "CancelledAt", "CreatedAt", "Currency", "DeliveredAt", "DeliveryCost", "DeliveryMethodId", "DeliveryMethodName", "OrderNumber", "PaidAt", "RefundedAt", "ShippedAt", "ShippingCity", "ShippingCounty", "ShippingFullName", "ShippingPhone", "ShippingPostalCode", "ShippingStreet", "Status", "StripeCheckoutSessionId", "StripePaymentIntentId", "Subtotal", "Total", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 10ul, null, new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Utc), "RON", null, 12.00m, 3ul, "Easybox / Locker", "GK-20261205-E5F6G7", null, null, null, "București", "București", "Alexandru Popescu", "0721111222", "030167", "Bulevardul Unirii nr. 45, bl. E3, ap. 12", "unpaid", "cs_test_seed_0010", null, 198.50m, 210.50m, new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Utc), 1ul },
                    { 12ul, new DateTime(2026, 11, 29, 20, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 29, 19, 0, 0, 0, DateTimeKind.Utc), "RON", null, 15.00m, 1ul, "Curier standard", "GK-20261129-M3N4P5", null, null, null, "Iași", "Iași", "Elena Vasilescu", "0733888999", "700506", "Bulevardul Carol I nr. 11, bl. A2, ap. 9", "cancelled", "cs_test_seed_0012", null, 249.00m, 264.00m, new DateTime(2026, 11, 29, 20, 30, 0, 0, DateTimeKind.Utc), 6ul }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "Id", "CancelledAt", "CreatedAt", "Currency", "DeliveredAt", "DeliveryCost", "DeliveryMethodId", "DeliveryMethodName", "OrderNumber", "PaidAt", "RefundedAt", "ShippedAt", "ShippingCity", "ShippingCounty", "ShippingFullName", "ShippingPhone", "ShippingPostalCode", "ShippingStreet", "Status", "StockDeducted", "StripeCheckoutSessionId", "StripePaymentIntentId", "Subtotal", "Total", "UpdatedAt", "UserId" },
                values: new object[] { 13ul, null, new DateTime(2026, 11, 8, 13, 0, 0, 0, DateTimeKind.Utc), "RON", new DateTime(2026, 11, 12, 12, 0, 0, 0, DateTimeKind.Utc), 9.00m, 8ul, "Curier economic (Retras)", "GK-20261108-Q6R7S8", new DateTime(2026, 11, 8, 13, 4, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 11, 9, 8, 0, 0, 0, DateTimeKind.Utc), "Sibiu", "Sibiu", "Mihai Constantinescu", "0722555888", "550028", "Str. Independenței nr. 7", "delivered", true, "cs_test_seed_0013", "pi_test_seed_0013", 249.00m, 258.00m, new DateTime(2026, 11, 12, 12, 0, 0, 0, DateTimeKind.Utc), 10ul });

            migrationBuilder.InsertData(
                table: "product_categories",
                columns: new[] { "CategoryId", "ProductId", "CreatedAt", "DeletedAt", "UpdatedAt" },
                values: new object[,]
                {
                    { 7ul, 38ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10ul, 38ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12ul, 39ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 16ul, 39ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 19ul, 39ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1ul, 40ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10ul, 40ul, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "reviews",
                columns: new[] { "Id", "Body", "CreatedAt", "ProductId", "Rating", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 3ul, null, new DateTime(2026, 12, 2, 12, 0, 0, 0, DateTimeKind.Utc), 1ul, 5, new DateTime(2026, 12, 2, 12, 0, 0, 0, DateTimeKind.Utc), 8ul },
                    { 8ul, "Ediție excelentă, tipar clar și ridicare din magazin fără probleme.", new DateTime(2026, 11, 23, 16, 45, 0, 0, DateTimeKind.Utc), 16ul, 5, new DateTime(2026, 11, 23, 16, 45, 0, 0, DateTimeKind.Utc), 6ul },
                    { 9ul, "Strategie profundă și rejucabilitate uriașă, chiar dacă tablele de jucător sunt simple.", new DateTime(2026, 12, 1, 19, 30, 0, 0, DateTimeKind.Utc), 4ul, 4, new DateTime(2026, 12, 1, 19, 30, 0, 0, DateTimeKind.Utc), 7ul },
                    { 10ul, "Nu a fost pe gustul nostru, preferăm jocuri cu mai puțin noroc la cărți.", new DateTime(2026, 12, 2, 10, 15, 0, 0, DateTimeKind.Utc), 7ul, 2, new DateTime(2026, 12, 2, 10, 15, 0, 0, DateTimeKind.Utc), 7ul },
                    { 11ul, null, new DateTime(2026, 12, 3, 14, 0, 0, 0, DateTimeKind.Utc), 8ul, 4, new DateTime(2026, 12, 3, 14, 0, 0, 0, DateTimeKind.Utc), 8ul }
                });

            migrationBuilder.InsertData(
                table: "wishlist_entries",
                columns: new[] { "ProductId", "UserId", "CreatedAt" },
                values: new object[,]
                {
                    { 38ul, 1ul, new DateTime(2026, 11, 20, 14, 0, 0, 0, DateTimeKind.Utc) },
                    { 39ul, 2ul, new DateTime(2026, 11, 22, 16, 0, 0, 0, DateTimeKind.Utc) },
                    { 17ul, 6ul, new DateTime(2026, 11, 28, 11, 0, 0, 0, DateTimeKind.Utc) },
                    { 15ul, 7ul, new DateTime(2026, 12, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
                    { 34ul, 8ul, new DateTime(2026, 12, 3, 18, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "order_items",
                columns: new[] { "OrderId", "ProductId", "ProductName", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 3ul, 5ul, "Gloomhaven", 1u, 699.00m },
                    { 3ul, 24ul, "Set de 7 zaruri poliedrice", 2u, 59.00m },
                    { 4ul, 16ul, "Dungeons & Dragons: Player's Handbook", 1u, 229.00m },
                    { 4ul, 25ul, "Paravan pentru Dungeon Master", 1u, 119.00m },
                    { 5ul, 4ul, "Terraforming Mars", 1u, 299.99m },
                    { 5ul, 7ul, "7 Wonders Duel", 1u, 139.00m },
                    { 6ul, 1ul, "Catan", 1u, 189.99m },
                    { 6ul, 8ul, "Codenames", 1u, 95.00m },
                    { 7ul, 3ul, "Ticket to Ride: Europe", 1u, 219.00m },
                    { 7ul, 33ul, "Cană cu temă de zaruri", 1u, 55.00m },
                    { 9ul, 11ul, "Wingspan", 1u, 275.00m },
                    { 10ul, 2ul, "Carcassonne", 1u, 149.50m },
                    { 10ul, 36ul, "Huse pentru cărți – Albastru", 1u, 49.00m },
                    { 12ul, 18ul, "Call of Cthulhu: Keeper Rulebook", 1u, 249.00m },
                    { 13ul, 40ul, "Catan: Ediție Aniversară (Retras)", 1u, 249.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 1ul);

            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 2ul);

            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 3ul);

            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 4ul);

            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 5ul);

            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 6ul);

            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 7ul);

            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 8ul);

            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 9ul);

            migrationBuilder.DeleteData(
                table: "addresses",
                keyColumn: "Id",
                keyValue: 10ul);

            migrationBuilder.DeleteData(
                table: "cart_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 4ul, 1ul });

            migrationBuilder.DeleteData(
                table: "cart_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 20ul, 1ul });

            migrationBuilder.DeleteData(
                table: "cart_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 11ul, 2ul });

            migrationBuilder.DeleteData(
                table: "cart_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 39ul, 2ul });

            migrationBuilder.DeleteData(
                table: "cart_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 24ul, 3ul });

            migrationBuilder.DeleteData(
                table: "cart_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 38ul, 3ul });

            migrationBuilder.DeleteData(
                table: "cart_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 16ul, 6ul });

            migrationBuilder.DeleteData(
                table: "cart_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 9ul, 8ul });

            migrationBuilder.DeleteData(
                table: "cart_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 40ul, 8ul });

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "Id",
                keyValue: 26ul);

            migrationBuilder.DeleteData(
                table: "delivery_methods",
                keyColumn: "Id",
                keyValue: 7ul);

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 1ul, 1ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 1ul, 20ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 2ul, 1ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 2ul, 10ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 3ul, 5ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 3ul, 24ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 4ul, 16ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 4ul, 25ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 5ul, 4ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 5ul, 7ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 6ul, 1ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 6ul, 8ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 7ul, 3ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 7ul, 33ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 8ul, 6ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 8ul, 21ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 9ul, 11ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 10ul, 2ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 10ul, 36ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 11ul, 12ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 12ul, 18ul });

            migrationBuilder.DeleteData(
                table: "order_items",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 13ul, 40ul });

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0001");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0002");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0003");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0004");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0005");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0006");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0007");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0008");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0009");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0010");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0011");

            migrationBuilder.DeleteData(
                table: "processed_stripe_events",
                keyColumn: "EventId",
                keyValue: "evt_seed_0012");

            migrationBuilder.DeleteData(
                table: "product_categories",
                keyColumns: new[] { "CategoryId", "ProductId" },
                keyValues: new object[] { 7ul, 38ul });

            migrationBuilder.DeleteData(
                table: "product_categories",
                keyColumns: new[] { "CategoryId", "ProductId" },
                keyValues: new object[] { 10ul, 38ul });

            migrationBuilder.DeleteData(
                table: "product_categories",
                keyColumns: new[] { "CategoryId", "ProductId" },
                keyValues: new object[] { 12ul, 39ul });

            migrationBuilder.DeleteData(
                table: "product_categories",
                keyColumns: new[] { "CategoryId", "ProductId" },
                keyValues: new object[] { 16ul, 39ul });

            migrationBuilder.DeleteData(
                table: "product_categories",
                keyColumns: new[] { "CategoryId", "ProductId" },
                keyValues: new object[] { 19ul, 39ul });

            migrationBuilder.DeleteData(
                table: "product_categories",
                keyColumns: new[] { "CategoryId", "ProductId" },
                keyValues: new object[] { 1ul, 40ul });

            migrationBuilder.DeleteData(
                table: "product_categories",
                keyColumns: new[] { "CategoryId", "ProductId" },
                keyValues: new object[] { 10ul, 40ul });

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 1ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 2ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 3ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 4ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 5ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 6ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 7ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 8ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 9ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 10ul);

            migrationBuilder.DeleteData(
                table: "reviews",
                keyColumn: "Id",
                keyValue: 11ul);

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: 9ul);

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 5ul, 1ul });

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 12ul, 1ul });

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 38ul, 1ul });

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 13ul, 2ul });

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 39ul, 2ul });

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 14ul, 3ul });

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 18ul, 3ul });

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 17ul, 6ul });

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 15ul, 7ul });

            migrationBuilder.DeleteData(
                table: "wishlist_entries",
                keyColumns: new[] { "ProductId", "UserId" },
                keyValues: new object[] { 34ul, 8ul });

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 1ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 2ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 3ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 4ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 5ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 6ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 7ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 8ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 9ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 10ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 11ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 12ul);

            migrationBuilder.DeleteData(
                table: "orders",
                keyColumn: "Id",
                keyValue: 13ul);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "Id",
                keyValue: 38ul);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "Id",
                keyValue: 39ul);

            migrationBuilder.DeleteData(
                table: "products",
                keyColumn: "Id",
                keyValue: 40ul);

            migrationBuilder.DeleteData(
                table: "delivery_methods",
                keyColumn: "Id",
                keyValue: 3ul);

            migrationBuilder.DeleteData(
                table: "delivery_methods",
                keyColumn: "Id",
                keyValue: 4ul);

            migrationBuilder.DeleteData(
                table: "delivery_methods",
                keyColumn: "Id",
                keyValue: 5ul);

            migrationBuilder.DeleteData(
                table: "delivery_methods",
                keyColumn: "Id",
                keyValue: 6ul);

            migrationBuilder.DeleteData(
                table: "delivery_methods",
                keyColumn: "Id",
                keyValue: 8ul);

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: 6ul);

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: 7ul);

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: 8ul);

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: 10ul);
        }
    }
}
