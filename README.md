# Meghana Chandran — ASP.NET Core Portfolio & Admin CMS

A responsive **ASP.NET Core 8 MVC** portfolio website built for **Meghana Chandran** (ASP.NET Full Stack Developer, Thrissur, Kerala), featuring a dynamic landing page (`About`, `Services`, `Portfolio`, `Contact`), dedicated project case study pages (`CrewConnect`, `Careeronix`, `HireSync`, `HomeEase`), cookie-based admin authentication, and an Admin Panel CMS with image uploads.

## Key Features

- **Interactive Landing Page (`/`)**:
  - Hero, About, Services, Portfolio, and Contact sections dynamically powered by the database.
  - Responsive across mobile, tablet, and desktop with dark/light theme toggle (`localStorage`), smooth scroll reveals, and animated category filtering.
  - AJAX Contact form that saves submissions directly to the Admin Inbox.
- **Dedicated Case Study Pages (`/portfolio/{slug}`)**:
  - Client details, completion date, tech stack tags, live/repo links, Challenge/Solution/Outcome narrative, screenshot gallery with lightbox modal, and related case studies.
- **Secure Admin Authentication (`/Account/Login`)**:
  - Cookie authentication (`HttpOnly`, `SameSite=Lax`), PBKDF2 password hashing (`IPasswordHasher<AdminUser>`), `[Authorize(Roles = "Admin")]` route protection, and password rotation.
- **Admin Dashboard (`/Admin`)**:
  - KPI overview cards, Projects & Case Studies CRUD, cover + multi-image gallery uploads, one-click Publish/Unpublish toggle, Categories CRUD, Services CRUD, Site Profile/About editor, and Contact Inbox.

## Default Admin Credentials (Local / Initial Seed)

- **Login URL:** `/Account/Login`
- **Email:** `admin@portfoliostudio.dev`
- **Password:** `Admin@12345!`

> Change these immediately in **Admin Panel -> Account Security** (`/Admin/Security`) or via `AdminSeed__Email` / `AdminSeed__Password` environment variables before deploying live.

---

## Local Setup

```bash
dotnet restore
dotnet run --project src/PortfolioStudio/PortfolioStudio.csproj
```

By default, local development uses zero-config SQLite (`App_Data/portfolio.db`) and automatically initializes schema + sample case studies on first launch.

### Using Microsoft SQL Server Locally or in Production

1. (Optional) Execute `Database/schema.sql` against your SQL Server / Azure SQL database to create all tables, indexes, and stored procedures. *(The app also runs `EnsureCreatedAsync()` and seeds initial content automatically if tables don't exist yet.)*
2. Configure environment variables or `appsettings.json`:
   ```json
   "DatabaseProvider": "SqlServer",
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=PortfolioStudioDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
   }
   ```

---

## Free Live Deployment Options

### Option 1: MonsterASP.NET (Free .NET + MS SQL Server, No Credit Card)
1. Create a free account on MonsterASP.NET and provision a Website (.NET 8) + MS SQL Server database.
2. Publish locally:
   ```bash
   dotnet publish src/PortfolioStudio/PortfolioStudio.csproj -c Release -o ./publish
   ```
3. Set `DatabaseProvider=SqlServer` and `ConnectionStrings__DefaultConnection=<your MonsterASP MSSQL connection string>` (or edit `appsettings.json` / Web Deploy config).
4. Upload `./publish` via FTP/Web Deploy. Local `wwwroot/uploads` persists on MonsterASP.NET.

### Option 2: Microsoft Azure (App Service F1 + Azure SQL Free Offer)
1. Create an **Azure SQL Database** (Free offer) and an **App Service Plan (F1 Free)** running `.NET 8`.
2. Set App Service Application Settings:
   - `DatabaseProvider` = `SqlServer`
   - `ConnectionStrings__DefaultConnection` = `<Azure SQL ADO.NET connection string>`
   - `AdminSeed__Password` = `<your secure password>`
3. Deploy via GitHub Actions or `az webapp up`.

### Option 3: Render (Docker) + Neon PostgreSQL (100% Free, No Card)
1. Create a free PostgreSQL database on **Neon** (`neon.tech`) and copy the connection URI.
2. Push this repo to GitHub and create a **New Blueprint** or **Web Service (Docker)** on **Render** (`render.com`).
3. Set environment variables:
   - `DatabaseProvider` = `PostgreSql`
   - `ConnectionStrings__DefaultConnection` = `<your Neon postgresql:// URI>`
   - *(Recommended for persistent uploaded images on Render)* `Cloudinary__CloudName`, `Cloudinary__ApiKey`, `Cloudinary__ApiSecret`
