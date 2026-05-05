using ProjectManagement.Domain.Constants;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.ValueObjects;
using ProjectManagement.Infrastructure.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagement.Infrastructure.Data;

public static class InitialiserExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

        await initialiser.InitialiseAsync();
        await initialiser.SeedAsync();
    }
}

public class ApplicationDbContextInitialiser
{
    private readonly ILogger<ApplicationDbContextInitialiser> _logger;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public ApplicationDbContextInitialiser(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            // See https://jasontaylor.dev/ef-core-database-initialisation-strategies
            //Uncomment the following lines if you want to delete and recreate the database on each run (useful for development/testing)
            await _context.Database.EnsureDeletedAsync();
            await _context.Database.EnsureCreatedAsync();

            // Apply any pending migrations
            //await _context.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    public async Task TrySeedAsync()
    {
        // Default roles
        var administratorRole = new IdentityRole(Roles.Administrator);

        if (_roleManager.Roles.All(r => r.Name != administratorRole.Name))
        {
            await _roleManager.CreateAsync(administratorRole);
        }

        // Default users
        var administrator = new ApplicationUser { UserName = "administrator@localhost", Email = "administrator@localhost" };

        if (_userManager.Users.All(u => u.UserName != administrator.UserName))
        {
            await _userManager.CreateAsync(administrator, "Administrator1!");
            if (!string.IsNullOrWhiteSpace(administratorRole.Name))
            {
                await _userManager.AddToRolesAsync(administrator, new [] { administratorRole.Name });
            }
        }

        // Seed team members
        var teamMembers = new[]
        {
            new ApplicationUser { UserName = "sarah.chen@dev.com",    Email = "sarah.chen@dev.com" },
            new ApplicationUser { UserName = "james.wright@dev.com",  Email = "james.wright@dev.com" },
            new ApplicationUser { UserName = "priya.patel@dev.com",   Email = "priya.patel@dev.com" },
            new ApplicationUser { UserName = "marcus.johnson@dev.com",Email = "marcus.johnson@dev.com" }
        };

        foreach (var member in teamMembers)
        {
            if (_userManager.Users.All(u => u.UserName != member.UserName))
                await _userManager.CreateAsync(member, "Password1!");
            if (!string.IsNullOrWhiteSpace(administratorRole.Name))
            {
                await _userManager.AddToRolesAsync(administrator, new[] { administratorRole.Name });
            }
        }

        // Seed default statuses for Project Management
        if (!_context.Statuses.Any())
        {
            _context.Statuses.AddRange(
                new Status { Name = "To Do", Order = 1, Description = "Tasks that need to be started" },
                new Status { Name = "In Progress", Order = 2, Description = "Tasks currently being worked on" },
                new Status { Name = "Done", Order = 3, Description = "Completed tasks" }
            );

            await _context.SaveChangesAsync();
        }

        // Seed sample projects with realistic to-do items
        if (!_context.Projects.Any())
        {
            var sarah  = await _userManager.FindByEmailAsync("sarah.chen@dev.com");
            var james  = await _userManager.FindByEmailAsync("james.wright@dev.com");
            var priya  = await _userManager.FindByEmailAsync("priya.patel@dev.com");
            var marcus = await _userManager.FindByEmailAsync("marcus.johnson@dev.com");

            var todoId       = (await _context.Statuses.FirstAsync(s => s.Name == "To Do")).Id;
            var inProgressId = (await _context.Statuses.FirstAsync(s => s.Name == "In Progress")).Id;
            var doneId       = (await _context.Statuses.FirstAsync(s => s.Name == "Done")).Id;

            var now = DateTime.UtcNow;

            var cp  = new Project { Title = "Customer Portal", ProjectKey = "CP1",  Description = "Web portal for customers to manage accounts, billing, and support tickets" };
            var api = new Project { Title = "API Platform",    ProjectKey = "API1", Description = "RESTful API platform with rate limiting, API key management, and webhook delivery" };
            var mob = new Project { Title = "Mobile App",      ProjectKey = "MOB1", Description = "Cross-platform mobile application built with React Native for iOS and Android" };
            var ecom = new Project { Title = "E-Commerce Platform", ProjectKey = "ECOM1", Description = "Full-featured online store with product catalog, cart, checkout, and order management" };
            var ops = new Project { Title = "DevOps & Infrastructure", ProjectKey = "OPS1", Description = "CI/CD pipelines, container orchestration, observability, and cloud cost optimisation" };
            var data = new Project { Title = "Data Analytics", ProjectKey = "DATA1", Description = "Business intelligence dashboard with real-time reporting, ETL pipelines, and ML model serving" };


            _context.Projects.AddRange(cp, api, mob, ecom, ops, data);
            await _context.SaveChangesAsync();

            _context.ProjectToDoItems.AddRange(
                new ProjectToDoItem
                {
                    Title = "Set up Angular project structure",
                    Description = "Bootstrap the Angular workspace, configure routing and lazy loading for all feature modules",
                    ProjectId = cp.Id, StatusId = doneId,
                    ReporterId = marcus!.Id, AssigneeId = sarah!.Id,
                    DueDate = now.AddDays(-20)
                },
                new ProjectToDoItem
                {
                    Title = "Design login and registration screens",
                    Description = "Wireframes approved — implement with reactive forms, client-side validation, and accessible error messages",
                    ProjectId = cp.Id, StatusId = doneId,
                    ReporterId = marcus.Id, AssigneeId = sarah.Id,
                    DueDate = now.AddDays(-14)
                },
                new ProjectToDoItem
                {
                    Title = "Implement dashboard with usage stats",
                    Description = "Charts for active users, invoices, and support tickets using Chart.js. Data should refresh every 30 seconds without a full page reload",
                    ProjectId = cp.Id, StatusId = inProgressId,
                    ReporterId = marcus.Id, AssigneeId = james!.Id,
                    DueDate = now.AddDays(5)
                },
                new ProjectToDoItem
                {
                    Title = "Build account settings page",
                    Description = "Allow users to update their profile picture, change password, and manage notification preferences per channel (email, SMS, push)",
                    ProjectId = cp.Id, StatusId = inProgressId,
                    ReporterId = marcus.Id, AssigneeId = sarah.Id,
                    DueDate = now.AddDays(8)
                },
                new ProjectToDoItem
                {
                    Title = "Add two-factor authentication",
                    Description = "Integrate TOTP-based 2FA with QR code enrollment flow, backup recovery codes, and a remember-this-device option for 30 days",
                    ProjectId = cp.Id, StatusId = todoId,
                    ReporterId = marcus.Id, AssigneeId = james.Id,
                    DueDate = now.AddDays(15)
                },
                new ProjectToDoItem
                {
                    Title = "Write end-to-end tests for checkout flow",
                    Description = "Cover happy path, card decline, and session timeout scenarios using Playwright. Target 95% coverage on all critical payment paths",
                    ProjectId = cp.Id, StatusId = todoId,
                    ReporterId = marcus.Id, AssigneeId = priya!.Id,
                    DueDate = now.AddDays(20)
                },

                // ── API Platform ─────────────────────────────────────────────
                new ProjectToDoItem
                {
                    Title = "Define OpenAPI spec for v1 endpoints",
                    Description = "Document all REST endpoints, request/response schemas, error codes, and authentication flows using Swagger annotations in the codebase",
                    ProjectId = api.Id, StatusId = doneId,
                    ReporterId = marcus.Id, AssigneeId = james.Id,
                    DueDate = now.AddDays(-18)
                },
                new ProjectToDoItem
                {
                    Title = "Implement rate limiting middleware",
                    Description = "Token bucket algorithm with per-client configurable limits stored in Redis. Return 429 with Retry-After header. Support burst allowance for premium tiers",
                    ProjectId = api.Id, StatusId = inProgressId,
                    ReporterId = marcus.Id, AssigneeId = james.Id,
                    DueDate = now.AddDays(4)
                },
                new ProjectToDoItem
                {
                    Title = "Add API key management",
                    Description = "Generate, revoke, and scope API keys per tenant. Keys must be hashed at rest using PBKDF2. Include audit log for all key creation and revocation events",
                    ProjectId = api.Id, StatusId = inProgressId,
                    ReporterId = marcus.Id, AssigneeId = sarah.Id,
                    DueDate = now.AddDays(7)
                },
                new ProjectToDoItem
                {
                    Title = "Set up webhook delivery system",
                    Description = "Retry failed webhook deliveries with exponential backoff (1s, 2s, 4s, 8s, 16s). Move to dead-letter queue after 5 failures. Build dashboard showing delivery status",
                    ProjectId = api.Id, StatusId = todoId,
                    ReporterId = marcus.Id, AssigneeId = james.Id,
                    DueDate = now.AddDays(18)
                },
                new ProjectToDoItem
                {
                    Title = "Performance test under 1000 RPS",
                    Description = "Use k6 to simulate sustained load. Identify bottlenecks in DB queries and middleware chains. Target p99 latency under 200ms with 1000 concurrent virtual users",
                    ProjectId = api.Id, StatusId = todoId,
                    ReporterId = marcus.Id, AssigneeId = priya.Id,
                    DueDate = now.AddDays(25)
                },

                // ── Mobile App ────────────────────────────────────────────────
                new ProjectToDoItem
                {
                    Title = "Create React Native project skeleton",
                    Description = "Set up navigation stack with React Navigation v6, configure light/dark theming, and establish shared component library documented in Storybook",
                    ProjectId = mob.Id, StatusId = doneId,
                    ReporterId = marcus.Id, AssigneeId = sarah.Id,
                    DueDate = now.AddDays(-25)
                },
                new ProjectToDoItem
                {
                    Title = "Build offline-first sync engine",
                    Description = "Queue mutations locally using WatermelonDB (SQLite). Replay queue on reconnect with last-write-wins conflict resolution. Show live sync status indicator in the app header",
                    ProjectId = mob.Id, StatusId = inProgressId,
                    ReporterId = marcus.Id, AssigneeId = james.Id,
                    DueDate = now.AddDays(10)
                },
                new ProjectToDoItem
                {
                    Title = "Implement push notifications",
                    Description = "FCM for Android, APNs for iOS. Unified device token management on the backend. Support deep linking so tapping a notification navigates directly to the relevant screen",
                    ProjectId = mob.Id, StatusId = todoId,
                    ReporterId = marcus.Id, AssigneeId = sarah.Id,
                    DueDate = now.AddDays(22)
                },
                new ProjectToDoItem
                {
                    Title = "Submit to App Store and Play Store",
                    Description = "Prepare screenshots for all required device sizes, write privacy policy, configure age rating, and complete the store review checklist. Coordinate release timing with the marketing team",
                    ProjectId = mob.Id, StatusId = todoId,
                    ReporterId = marcus.Id, AssigneeId = priya.Id,
                    DueDate = now.AddDays(30)
                },
                // ── E-Commerce Platform ────────────────────────────────────────

                new ProjectToDoItem
                {
                    Title = "Design product catalogue data model",
                    Description = "Model SKUs, variants (size/colour), inventory levels, and pricing tiers. Include soft-delete for discontinued products and a full audit trail for price changes",
                    ProjectId = ecom.Id,
                    StatusId = doneId,
                    ReporterId = sarah!.Id,
                    AssigneeId = james!.Id,
                    DueDate = now.AddDays(-22)
                },
                new ProjectToDoItem
                {
                    Title = "Build product listing and search",
                    Description = "Faceted search with Elasticsearch: filter by category, price range, rating, and availability. Implement typo-tolerant full-text search and keyword highlighting in results",
                    ProjectId = ecom.Id,
                    StatusId = doneId,
                    ReporterId = sarah.Id,
                    AssigneeId = priya!.Id,
                    DueDate = now.AddDays(-10)
                },
                new ProjectToDoItem
                {
                    Title = "Implement shopping cart with persistence",
                    Description = "Guest cart stored in localStorage, synced to server on login. Handle concurrent cart merges. Emit CartUpdated domain event consumed by inventory reservation service",
                    ProjectId = ecom.Id,
                    StatusId = inProgressId,
                    ReporterId = sarah.Id,
                    AssigneeId = james.Id,
                    DueDate = now.AddDays(6)
                },
                new ProjectToDoItem
                {
                    Title = "Integrate Stripe checkout",
                    Description = "Use Stripe Payment Element for card, Apple Pay, and Google Pay. Handle webhooks for payment_intent.succeeded and payment_intent.payment_failed. Store receipts with idempotency keys",
                    ProjectId = ecom.Id,
                    StatusId = inProgressId,
                    ReporterId = sarah.Id,
                    AssigneeId = sarah.Id,
                    DueDate = now.AddDays(12)
                },
                new ProjectToDoItem
                {
                    Title = "Build order management and tracking",
                    Description = "Order lifecycle: pending → confirmed → shipped → delivered → returned. Send transactional emails at each stage. Expose tracking number and estimated delivery via carrier APIs (FedEx, UPS)",
                    ProjectId = ecom.Id,
                    StatusId = todoId,
                    ReporterId = sarah.Id,
                    AssigneeId = marcus!.Id,
                    DueDate = now.AddDays(21)
                },
                new ProjectToDoItem
                {
                    Title = "Add product reviews and ratings",
                    Description = "Verified-purchase gating, profanity filtering, and a moderation queue. Aggregate rating shown as star widget. Sort reviews by helpfulness votes. Paginate with cursor-based pagination",
                    ProjectId = ecom.Id,
                    StatusId = todoId,
                    ReporterId = sarah.Id,
                    AssigneeId = priya.Id,
                    DueDate = now.AddDays(28)
                },


                // ── DevOps & Infrastructure ────────────────────────────────────
                new ProjectToDoItem
                {
                    Title = "Containerise all services with Docker",
                    Description = "Write multi-stage Dockerfiles for each service. Minimise image size using distroless base images. Publish to private Azure Container Registry with semantic version tags on each merge to main",
                    ProjectId = ops.Id,
                    StatusId = doneId,
                    ReporterId = james.Id,
                    AssigneeId = james.Id,
                    DueDate = now.AddDays(-30)
                },
                new ProjectToDoItem
                {
                    Title = "Set up GitHub Actions CI pipeline",
                    Description = "Build, test, lint, and SAST scan on every pull request. Cache NuGet and npm layers. Enforce branch protection: require 2 approvals and a green pipeline before merge to main",
                    ProjectId = ops.Id,
                    StatusId = doneId,
                    ReporterId = james.Id,
                    AssigneeId = priya.Id,
                    DueDate = now.AddDays(-18)
                },
                new ProjectToDoItem
                {
                    Title = "Configure Kubernetes cluster on AKS",
                    Description = "Provision via Terraform. Use namespaces per environment (dev/staging/prod). Configure Horizontal Pod Autoscaler with CPU and custom Prometheus metrics. Enable KEDA for queue-driven scaling",
                    ProjectId = ops.Id,
                    StatusId = inProgressId,
                    ReporterId = james.Id,
                    AssigneeId = james.Id,
                    DueDate = now.AddDays(9)
                },
                new ProjectToDoItem
                {
                    Title = "Deploy Prometheus and Grafana stack",
                    Description = "Scrape all service /metrics endpoints. Build dashboards for p50/p95/p99 latency, error rates, and saturation. Configure PagerDuty alerting with 5-minute evaluation windows and runbook links",
                    ProjectId = ops.Id,
                    StatusId = todoId,
                    ReporterId = james.Id,
                    AssigneeId = marcus.Id,
                    DueDate = now.AddDays(14)
                },
                new ProjectToDoItem
                {
                    Title = "Implement blue/green deployment strategy",
                    Description = "Automate traffic shifting in NGINX Ingress: 10% canary → 50% → 100% over 30 minutes. Automated rollback triggered if error rate exceeds 1% during promotion. Integrate with Argo Rollouts",
                    ProjectId = ops.Id,
                    StatusId = todoId,
                    ReporterId = james.Id,
                    AssigneeId = priya.Id,
                    DueDate = now.AddDays(20)
                },
                new ProjectToDoItem
                {
                    Title = "Cloud cost optimisation audit",
                    Description = "Analyse Azure cost reports for idle resources, right-sizing opportunities, and reserved instance candidates. Target 20% monthly spend reduction. Present findings to CTO with payback period calculations",
                    ProjectId = ops.Id,
                    StatusId = todoId,
                    ReporterId = james.Id,
                    AssigneeId = james.Id,
                    DueDate = now.AddDays(35)
                },


                // ── Data Analytics ─────────────────────────────────────────────
                new ProjectToDoItem
                {
                    Title = "Design star schema data warehouse",
                    Description = "Define fact tables for orders, events, and sessions. Build slowly changing dimension tables for customers, products, and geography. Document grain, cardinality, and update frequency for each table",
                    ProjectId = data.Id,
                    StatusId = doneId,
                    ReporterId = priya.Id,
                    AssigneeId = priya.Id,
                    DueDate = now.AddDays(-28)
                },
                new ProjectToDoItem
                {
                    Title = "Build ETL pipelines with dbt",
                    Description = "Source → staging → mart layers in dbt. Schedule incremental models every 15 minutes via Airflow DAGs. Add dbt tests for not_null, unique, and referential integrity on all primary and foreign keys",
                    ProjectId = data.Id,
                    StatusId = doneId,
                    ReporterId = priya.Id,
                    AssigneeId = marcus.Id,
                    DueDate = now.AddDays(-12)
                },
                new ProjectToDoItem
                {
                    Title = "Implement real-time event streaming",
                    Description = "Publish clickstream, cart, and checkout events to Kafka topics partitioned by user_id. Consume with Flink to compute rolling 5-minute and 1-hour aggregates written back to the warehouse",
                    ProjectId = data.Id,
                    StatusId = inProgressId,
                    ReporterId = priya.Id,
                    AssigneeId = james.Id,
                    DueDate = now.AddDays(11)
                },
                new ProjectToDoItem
                {
                    Title = "Build executive KPI dashboard",
                    Description = "Revenue, churn rate, CAC, and LTV tiles with week-over-week sparklines. Embed Chart.js into the Angular admin portal. Role-based access: executives see all regions, regional managers see their own",
                    ProjectId = data.Id,
                    StatusId = inProgressId,
                    ReporterId = priya.Id,
                    AssigneeId = sarah.Id,
                    DueDate = now.AddDays(16)
                },
                new ProjectToDoItem
                {
                    Title = "Train product recommendation model",
                    Description = "Collaborative filtering using implicit feedback (views, add-to-cart, purchases). Train in Azure ML, register model, and expose via a FastAPI inference endpoint. A/B test with 10% traffic split for 2 weeks",
                    ProjectId = data.Id,
                    StatusId = todoId,
                    ReporterId = priya.Id,
                    AssigneeId = priya.Id,
                    DueDate = now.AddDays(26)
                },
                new ProjectToDoItem
                {
                    Title = "Set up data quality monitoring",
                    Description = "Implement Great Expectations checkpoints on all mart tables. Alert on schema drift, null rate spikes, and distribution shifts. Publish data quality score to the Grafana observability stack",
                    ProjectId = data.Id,
                    StatusId = todoId,
                    ReporterId = priya.Id,
                    AssigneeId = marcus.Id,
                    DueDate = now.AddDays(33)
                }

            );

            await _context.SaveChangesAsync();
        }

        // Default data
        // Seed, if necessary
        if (!_context.TodoLists.Any())
        {
            _context.TodoLists.Add(new TodoList
            {
                Title = "Tasks",
                Colour = Colour.Green,
                Items =
                {
                    new TodoItem { Title = "Make a todo list 📃" },
                    new TodoItem { Title = "Check off the first item ✅" },
                    new TodoItem { Title = "Realise you've already done two things on the list! 🤯"},
                    new TodoItem { Title = "Reward yourself with a nice, long nap 🏆" },
                }
            });

            await _context.SaveChangesAsync();
        }
    }
}
