# GamersKeep

An E-Commerce web application for Board Game fans and TTRPG enthusiasts, built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, and **MySQL 8.0**.

## Tech Stack

- **Backend & Web UI:** ASP.NET Core MVC (.NET 10), Razor Views, AutoMapper, BCrypt
- **Database:** MySQL 8.0, Entity Framework Core (Pomelo MySQL provider)
- **Payments:** Stripe Checkout & Webhooks (`Stripe.net`)
- **Transactional Email:** MailKit + Mailtrap SMTP Sandbox (with background dispatch queue)
- **Containerization:** All-in-one Docker image (ASP.NET Core app + embedded MySQL 8.0)
- **Testing:** MSTest, NSubstitute, Testcontainers (`MySql`)

---

## Installation

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) *(required for the all-in-one container and MySQL integration tests)*
- [Stripe CLI](https://docs.stripe.com/stripe-cli) *(optional — needed only to forward real Stripe webhooks to `localhost`)*
- Local MySQL 8.0 instance *(optional — only needed if running outside Docker)*

### 1. Clone & Restore

```powershell
git clone <repository-url>
cd GamersKeep
dotnet restore
```

### 2. Configure Secrets (Optional)

Both **Stripe** and **Mailtrap** automatically fall back to local simulation mode if credentials are not provided. To test real Stripe Checkout payments and Mailtrap emails, store your test credentials in .NET `user-secrets` (from the solution root):

```powershell
# Stripe (Test Mode keys from Stripe Dashboard -> Developers -> API keys)
dotnet user-secrets set "Stripe:PublishableKey" "pk_test_..." --project Application
dotnet user-secrets set "Stripe:SecretKey" "sk_test_..." --project Application
dotnet user-secrets set "Stripe:WebhookSecret" "whsec_..." --project Application

# Mailtrap SMTP Sandbox (from Mailtrap -> Email Testing -> Inboxes -> SMTP Settings)
dotnet user-secrets set "Mailtrap:Username" "<your-mailtrap-username>" --project Application
dotnet user-secrets set "Mailtrap:Password" "<your-mailtrap-password>" --project Application
```

> **Note:** When running via `.\debug.ps1`, your local `Microsoft\UserSecrets` directory is automatically mounted read-only into the container, and `Stripe:SuccessUrl` / `Stripe:CancelUrl` / `ConnectionStrings:DbDevConnection` are automatically overridden for the container environment.

---

## Running the Application

### Option 1: Docker All-in-One Container (Recommended)

The helper script [debug.ps1](debug.ps1) builds and runs a single container containing both the ASP.NET Core application and a persistent MySQL 8.0 database. On startup, the app automatically applies all EF Core migrations and seeds the database.

From the solution root in PowerShell:

```powershell
# Build, start the container, and follow logs (available at http://localhost:8080):
.\debug.ps1

# Useful options:
.\debug.ps1 -NoLogs      # Build and run, then return to the prompt
.\debug.ps1 -ExposeDb    # Also expose MySQL on 127.0.0.1:3307
.\debug.ps1 -ResetDb     # Wipe the persistent database volume and re-seed from scratch
.\debug.ps1 -Port 8090   # Run the web app on a custom host port
.\debug.ps1 -Stop        # Stop and remove the container
```

#### Testing Stripe Webhooks Locally

Keep the Stripe CLI running in a separate terminal while testing checkout so `checkout.session.completed` events mark orders as **Paid**, deduct stock, clear the cart, and enqueue confirmation emails:

```powershell
stripe listen --events checkout.session.completed,checkout.session.expired,payment_intent.payment_failed --forward-to http://localhost:8080/api/stripe/webhook
```

Copy the `whsec_...` signing secret printed by `stripe listen` into `user-secrets` (`Stripe:WebhookSecret`) and restart the container with `docker restart gamerskeep`.  
On the Stripe Checkout page, use test card `4242 4242 4242 4242` with any future expiry date and 3-digit CVC.

### Option 2: Running Locally Without Docker

1. Configure your local MySQL connection string:
   ```powershell
   dotnet user-secrets set "ConnectionStrings:DbDevConnection" "server=localhost;port=3306;database=gamerskeep;user=<user>;password=<password>" --project Application
   ```
2. Run the application (migrations and seed data are applied automatically on startup):
   ```powershell
   dotnet run --project Application --launch-profile https
   ```
   The app will be available at `https://localhost:7252` (or `http://localhost:5063`).

### Debugging with Visual Studio

After starting the container with `.\debug.ps1`:

1. In Visual Studio, go to **Debug** > **Attach to Process** (`Ctrl+Alt+P`).
2. Set **Connection type** to **Docker (Linux Container)**.
3. Select the `gamerskeep` container.
4. Select the `dotnet` process to attach.

### Running Automated Tests

```powershell
dotnet test
```

> Integration tests use **Testcontainers** (`mysql:8.4`), so Docker Desktop must be running when executing the full suite.

### Automated Daily Database Backups

The hosted service `DatabaseBackupWorker` automatically creates gzip-compressed SQL backups (`<db>_yyyyMMdd_HHmmss.sql.gz`) every day at `02:00 UTC` (plus a catch-up backup on startup if no backup exists from the last 24 hours) and prunes backups older than 7 days:

- **In Docker (`.\debug.ps1`):** Uses `/usr/bin/mysqldump` inside the container and persists backups to the `./backups` folder on your host (preserved even across `-ResetDb`).
- **Running locally (`dotnet run` / Visual Studio):** Uses `mysqldump` if installed, or automatically falls back to a built-in consistent-snapshot SQL exporter over `MySqlConnector`, saving files to `Application/backups/`.
- Configure schedule, directory, retention, or enable/disable under the `DatabaseBackup` section in `Application/appsettings.json` (or via `DatabaseBackup__*` environment variables).

---

## Test Accounts

Sign in at `/Account/Login` using the **Username** and password **`Admin123!`** (all seeded accounts share this default password):

| Username | Email | Role | Seeded Test Scenarios |
| :--- | :--- | :--- | :--- |
| `AdminMaster` | `admin1@gamerskeep.com` | **Admin** | Full access to `/Admin` (products, categories, orders, review moderation) |
| `KeeperAdmin` | `admin2@gamerskeep.com` | **Admin** | Secondary administrator account |
| `AlexGamer` | `alex@gamerskeep.com` | Customer | Multiple addresses (default, secondary, soft-deleted), Delivered/Shipped/Unpaid orders, active cart, wishlist, visible & admin-hidden reviews |
| `MariaBoard` | `maria@gamerskeep.com` | Customer | Delivered & Paid orders, cart with insufficient-stock validation edge case, visible reviews |
| `DanDice` | `dan@gamerskeep.com` | Customer | Address with no label, Delivered & Cancelled/Refunded orders, cart with out-of-stock item, reviews |
| `ElenaRPG` | `elena@gamerskeep.com` | Customer | Delivered order with an **unreviewed** product (*Paravan pentru Dungeon Master*) ready to test submitting a verified review, plus Cancelled (unpaid) order |
| `VladStrategist` | `vlad@gamerskeep.com` | Customer | Delivered & admin-confirmed Paid orders, multiple reviews (2–4 stars) |
| `IoanaMeeple` | `ioana@gamerskeep.com` | Customer | Delivered order, star-only reviews (no text comment), wishlist |
| `AndreiNewbie` | `andrei@gamerskeep.com` | Customer | Fresh empty account (no orders, addresses, cart, wishlist, or reviews) |

---

## Implemented Bonuses

The following bonus features have been implemented (**20 points total**):

| Code | Bonus | Points | Implementation Summary |
| :--- | :--- | :---: | :--- |
| **B1** | **Filtered search** | 5 | Combinable catalog filters by category, price range (`MinPrice` / `MaxPrice`), availability (`InStock` / out-of-stock), age rating, and search query, plus sorting by price and date added. All active filters and pagination parameters are preserved in the URL query string. |
| **B2** | **Recommendations** | 4 | Data-driven **"Similar products"** section on product detail pages (`ProductService.GetRecommendationsAsync`), computed dynamically from shared categories, product attributes, availability, and ratings rather than manual selection. |
| **B3** | **Reviews and ratings** | 4 | Verified-purchase reviews restricted to customers with a `Delivered` order containing the product (enforced in `ReviewService` and via a unique `(UserId, ProductId)` DB index). Average star ratings and review counts appear across catalog cards and detail pages; administrators can hide/unhide reviews from the Admin panel. |
| **B6** | **Transactional email** | 5 | Asynchronous order confirmation and cancellation emails enqueued via `IEmailQueue` and dispatched in the background by `EmailDispatchWorker` through `MailtrapSmtpEmailSender` (MailKit + Mailtrap SMTP sandbox, with simulation fallback when credentials are omitted). |
| **B7** | **Wishlist** | 2 | Authenticated users can add/remove favourite products from catalog listings and product detail pages, view their saved wishlist at `/Wishlist`, and move items directly into the shopping cart. |

---

## AI Usage Disclosure

AI tools were used during development to assist with:

- Writing automated unit and integration tests (`Tests/`)
- Investigating and resolving bugs
- Setting up containerization (`Application/Dockerfile` and `debug.ps1`)
