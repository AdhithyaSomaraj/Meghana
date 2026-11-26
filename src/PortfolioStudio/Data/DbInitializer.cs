using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortfolioStudio.Models;

namespace PortfolioStudio.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AdminUser>>();

        await db.Database.EnsureCreatedAsync();

        if (!await db.AdminUsers.AnyAsync())
        {
            var adminEmail = config["AdminSeed:Email"] ?? "admin@portfoliostudio.dev";
            var adminPassword = config["AdminSeed:Password"] ?? "Admin@12345!";
            var adminName = config["AdminSeed:FullName"] ?? "Portfolio Admin";

            var admin = new AdminUser
            {
                FullName = adminName,
                Email = adminEmail,
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            admin.PasswordHash = hasher.HashPassword(admin, adminPassword);
            db.AdminUsers.Add(admin);
            await db.SaveChangesAsync();
        }

        if (!await db.SiteProfiles.AnyAsync())
        {
            db.SiteProfiles.Add(new SiteProfile
            {
                FullName = "Alex Carter",
                Headline = "Building resilient .NET architectures & expressive digital experiences.",
                AboutSummary = "Full-stack software architect specializing in ASP.NET Core, SQL Server, cloud-native APIs, and modern interactive web interfaces.",
                AboutBio = "With over 6 years of experience shipping enterprise web applications and SaaS products, I bridge clean backend engineering with thoughtful UI/UX design. Every project is engineered for speed, accessibility, security, and maintainability—from relational database tuning to crisp interactive animations.\n\nAll sections, services, and case studies on this site are dynamically managed through the built-in Admin Panel without editing a single line of code.",
                ProfileImageUrl = "/images/seed/avatar.svg",
                ResumeUrl = "#contact",
                Email = "alex.carter@portfoliostudio.dev",
                Phone = "+1 (555) 234-8910",
                Location = "Bengaluru / Remote",
                GitHubUrl = "https://github.com",
                LinkedInUrl = "https://linkedin.com",
                UpdatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Services.AnyAsync())
        {
            db.Services.AddRange(
                new ServiceItem
                {
                    Title = "Full-Stack .NET Engineering",
                    Description = "Production-ready ASP.NET Core MVC, Razor, and Web API platforms engineered with clean architecture and automated testing.",
                    IconClass = "bi-layers",
                    DisplayOrder = 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new ServiceItem
                {
                    Title = "SQL & Database Architecture",
                    Description = "High-throughput Microsoft SQL Server & PostgreSQL schemas, indexing strategies, Entity Framework Core, and stored procedures.",
                    IconClass = "bi-database-check",
                    DisplayOrder = 2,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new ServiceItem
                {
                    Title = "Interactive UI/UX Design",
                    Description = "Responsive, mobile-first interfaces featuring purposeful micro-interactions, accessible typography, and fluid CSS animations.",
                    IconClass = "bi-palette2",
                    DisplayOrder = 3,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new ServiceItem
                {
                    Title = "Cloud Deployment & DevOps",
                    Description = "Containerized Docker pipelines, CI/CD automation, and zero-downtime cloud deployments across Azure, Render, and Linux hosts.",
                    IconClass = "bi-cloud-arrow-up",
                    DisplayOrder = 4,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Web Applications", Slug = "web-applications", DisplayOrder = 1, CreatedAt = DateTime.UtcNow },
                new Category { Name = "Cloud & APIs", Slug = "cloud-apis", DisplayOrder = 2, CreatedAt = DateTime.UtcNow },
                new Category { Name = "UI/UX Case Studies", Slug = "ui-ux-case-studies", DisplayOrder = 3, CreatedAt = DateTime.UtcNow },
                new Category { Name = "E-Commerce", Slug = "e-commerce", DisplayOrder = 4, CreatedAt = DateTime.UtcNow }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Projects.AnyAsync())
        {
            var webCat = await db.Categories.FirstAsync(c => c.Slug == "web-applications");
            var cloudCat = await db.Categories.FirstAsync(c => c.Slug == "cloud-apis");
            var uxCat = await db.Categories.FirstAsync(c => c.Slug == "ui-ux-case-studies");
            var ecomCat = await db.Categories.FirstAsync(c => c.Slug == "e-commerce");
            var admin = await db.AdminUsers.FirstOrDefaultAsync();

            var projects = new List<Project>
            {
                new()
                {
                    CategoryId = webCat.CategoryId,
                    Title = "FinPulse Treasury & Cashflow Suite",
                    Slug = "finpulse-treasury-suite",
                    ShortDescription = "Real-time multi-currency liquidity dashboard processing 120K+ daily ledger entries on ASP.NET Core and SQL Server.",
                    ThumbnailUrl = "/images/seed/project-fintech.svg",
                    ClientName = "FinPulse Global Ltd.",
                    ProjectDate = new DateOnly(2026, 2, 15),
                    TechStack = "ASP.NET Core 8, MS SQL Server, EF Core, Chart.js, SignalR",
                    LiveUrl = "https://example.com/finpulse",
                    RepoUrl = "https://github.com",
                    CaseStudyChallenge = "FinPulse's finance controllers struggled with fragmented Excel exports and 4-hour batch reconciliation delays across 14 regional bank feeds, leading to inaccurate end-of-day cash forecasting.",
                    CaseStudySolution = "Designed a normalized MS SQL Server ledger schema with covering indexes and stored-procedure aggregation pipelines, paired with an ASP.NET Core dashboard streaming real-time reconciliation status and interactive cashflow visualizations.",
                    CaseStudyOutcome = "Cut daily reconciliation latency from 4 hours to under 18 seconds, eliminated manual spreadsheet errors, and improved liquidity forecast accuracy by 34% across 40+ enterprise finance teams.",
                    IsPublished = true,
                    IsFeatured = true,
                    DisplayOrder = 1,
                    CreatedBy = admin?.AdminUserId,
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2),
                    Images = new List<ProjectImage>
                    {
                        new() { ImageUrl = "/images/seed/project-fintech.svg", Caption = "Executive Liquidity Overview", DisplayOrder = 1 },
                        new() { ImageUrl = "/images/seed/project-analytics.svg", Caption = "Automated Variance & Cashflow Drilldown", DisplayOrder = 2 }
                    }
                },
                new()
                {
                    CategoryId = ecomCat.CategoryId,
                    Title = "Veloce Headless Commerce Engine",
                    Slug = "veloce-headless-commerce",
                    ShortDescription = "High-conversion omnichannel storefront with sub-100ms catalog search, dynamic inventory locks, and unified checkout.",
                    ThumbnailUrl = "/images/seed/project-commerce.svg",
                    ClientName = "Veloce Retail Group",
                    ProjectDate = new DateOnly(2025, 11, 10),
                    TechStack = ".NET 8 Web API, SQL Server, Redis, Tailwind CSS, Stripe",
                    LiveUrl = "https://example.com/veloce",
                    RepoUrl = "https://github.com",
                    CaseStudyChallenge = "Flash sales routinely crashed Veloce's legacy monolithic storefront, overselling limited-edition stock and creating a 68% mobile cart abandonment rate.",
                    CaseStudySolution = "Architected an optimistic inventory reservation layer backed by SQL Server row-versioning and Redis caching, alongside an animated mobile-first storefront with one-tap checkout.",
                    CaseStudyOutcome = "Sustained 8,500 concurrent checkout sessions with zero oversells during Black Friday and increased mobile conversion rate by 41%.",
                    IsPublished = true,
                    IsFeatured = true,
                    DisplayOrder = 2,
                    CreatedBy = admin?.AdminUserId,
                    CreatedAt = DateTime.UtcNow.AddDays(-35),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5),
                    Images = new List<ProjectImage>
                    {
                        new() { ImageUrl = "/images/seed/project-commerce.svg", Caption = "Responsive Product Showcase & Cart Drawer", DisplayOrder = 1 }
                    }
                },
                new()
                {
                    CategoryId = cloudCat.CategoryId,
                    Title = "Aether Telemetry & API Gateway",
                    Slug = "aether-telemetry-gateway",
                    ShortDescription = "Distributed microservice observability hub aggregating structured traces, SLA alerts, and tenant rate-limits.",
                    ThumbnailUrl = "/images/seed/project-cloud.svg",
                    ClientName = "Aether Cloud Systems",
                    ProjectDate = new DateOnly(2025, 8, 22),
                    TechStack = "ASP.NET Core, Docker, OpenTelemetry, PostgreSQL, Azure",
                    LiveUrl = "https://example.com/aether",
                    RepoUrl = "https://github.com",
                    CaseStudyChallenge = "Engineering teams lacked unified visibility into latency spikes across 22 microservices, causing mean-time-to-resolution (MTTR) to exceed 90 minutes.",
                    CaseStudySolution = "Implemented an OpenTelemetry ingestion pipeline with automated anomaly thresholds, tenant-level API throttling, and an interactive trace waterfall inspector.",
                    CaseStudyOutcome = "Reduced incident MTTR by 62% and handled 15M+ daily telemetry events within a lean containerized budget.",
                    IsPublished = true,
                    IsFeatured = false,
                    DisplayOrder = 3,
                    CreatedBy = admin?.AdminUserId,
                    CreatedAt = DateTime.UtcNow.AddDays(-50),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10),
                    Images = new List<ProjectImage>
                    {
                        new() { ImageUrl = "/images/seed/project-cloud.svg", Caption = "Service Topology & SLA Heatmaps", DisplayOrder = 1 }
                    }
                },
                new()
                {
                    CategoryId = uxCat.CategoryId,
                    Title = "ClarityMed Clinical Intake Portal",
                    Slug = "claritymed-clinical-portal",
                    ShortDescription = "WCAG AA-compliant patient scheduling & digital intake experience designed for rapid triage across tablets and kiosks.",
                    ThumbnailUrl = "/images/seed/project-analytics.svg",
                    ClientName = "ClarityMed Health Network",
                    ProjectDate = new DateOnly(2025, 5, 4),
                    TechStack = "ASP.NET Core Razor, Bootstrap 5, SQL Server, TypeScript",
                    LiveUrl = "https://example.com/claritymed",
                    RepoUrl = "https://github.com",
                    CaseStudyChallenge = "Patients spent an average of 14 minutes filling out paper forms in clinic lobbies, leading to data re-entry errors and appointment bottlenecks.",
                    CaseStudySolution = "Conducted usability shadowing with 18 clinic nurses and designed a progressive step-by-step mobile intake wizard with auto-save and instant EHR sync.",
                    CaseStudyOutcome = "Cut lobby check-in time from 14 minutes to 3.5 minutes and achieved a 96% patient satisfaction score across 12 clinics.",
                    IsPublished = true,
                    IsFeatured = false,
                    DisplayOrder = 4,
                    CreatedBy = admin?.AdminUserId,
                    CreatedAt = DateTime.UtcNow.AddDays(-65),
                    UpdatedAt = DateTime.UtcNow.AddDays(-15),
                    Images = new List<ProjectImage>
                    {
                        new() { ImageUrl = "/images/seed/project-analytics.svg", Caption = "Step-by-Step Responsive Intake Flow", DisplayOrder = 1 }
                    }
                }
            };

            db.Projects.AddRange(projects);
            await db.SaveChangesAsync();
        }
    }
}
