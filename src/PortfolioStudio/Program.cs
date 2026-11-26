using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortfolioStudio.Data;
using PortfolioStudio.Models;
using PortfolioStudio.Services;

var builder = WebApplication.CreateBuilder(args);

var keysDir = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "keys");
Directory.CreateDirectory(keysDir);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysDir))
    .SetApplicationName("PortfolioStudio");

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();
builder.Services.AddScoped<IImageStorageService, ImageStorageService>();

var configuredProvider = builder.Configuration["DatabaseProvider"];
var rawConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL");

var provider = ResolveDatabaseProvider(configuredProvider, rawConnectionString);

builder.Services.AddDbContext<PortfolioDbContext>(options =>
{
    switch (provider)
    {
        case "SqlServer":
            if (string.IsNullOrWhiteSpace(rawConnectionString))
                throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required for SqlServer.");
            options.UseSqlServer(rawConnectionString);
            break;

        case "PostgreSql":
            if (string.IsNullOrWhiteSpace(rawConnectionString))
                throw new InvalidOperationException("ConnectionStrings:DefaultConnection or DATABASE_URL is required for PostgreSql.");
            options.UseNpgsql(NormalizePostgresConnectionString(rawConnectionString));
            break;

        default:
            var appDataDir = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
            Directory.CreateDirectory(appDataDir);
            var sqliteCs = string.IsNullOrWhiteSpace(rawConnectionString)
                ? $"Data Source={Path.Combine(appDataDir, "portfolio.db")}"
                : rawConnectionString;
            options.UseSqlite(sqliteCs);
            break;
    }
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "PortfolioStudio.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

await DbInitializer.InitializeAsync(app.Services, app.Configuration);

app.MapControllers();
app.MapDefaultControllerRoute();

app.Run();

static string ResolveDatabaseProvider(string? configured, string? connectionString)
{
    if (!string.IsNullOrWhiteSpace(configured))
        return configured.Trim();

    if (!string.IsNullOrWhiteSpace(connectionString))
    {
        if (connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
            connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase) ||
            connectionString.Contains("Host=", StringComparison.OrdinalIgnoreCase))
            return "PostgreSql";

        if (connectionString.Contains("Initial Catalog=", StringComparison.OrdinalIgnoreCase) ||
            connectionString.Contains("Server=", StringComparison.OrdinalIgnoreCase) ||
            connectionString.Contains("TrustServerCertificate=", StringComparison.OrdinalIgnoreCase))
            return "SqlServer";
    }

    return "Sqlite";
}

static string NormalizePostgresConnectionString(string input)
{
    if (!input.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
        !input.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        return input;

    var uri = new Uri(input);
    var userInfo = uri.UserInfo.Split(':', 2);
    var username = Uri.UnescapeDataString(userInfo[0]);
    var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
    var database = uri.AbsolutePath.TrimStart('/');
    var port = uri.Port > 0 ? uri.Port : 5432;

    return $"Host={uri.Host};Port={port};Database={database};Username={username};Password={password};SSL Mode=Require;Trust Server Certificate=true";
}
