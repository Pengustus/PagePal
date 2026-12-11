using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PagePal.Data;
using PagePal.Data.Entities;
using PagePal.Data.Repositories;
using PagePal.Services;

namespace PagePal.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Database Configuration (connection string comes from .NET User Secrets)
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' not found. Configure it with: " +
                "dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<connection-string>\" --project PagePal.Web");

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Repository / Unit of Work (resolved per request, shares the scoped DbContext)
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Business logic services
        builder.Services.AddPagePalServices();

        // Identity Configuration with 3 roles (Reader, Librarian, Admin)
        builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.SignIn.RequireConfirmedAccount = false;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 6;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Harden the authentication cookie (httpOnly, SameSite, HTTPS-only outside development)
        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";
        });

        // MVC Controllers & Views
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // Apply pending migrations and seed initial data
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<Program>>();

            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>();

                await context.Database.MigrateAsync();
                await DbSeeder.SeedCatalogueAsync(context);

                var demoPassword = app.Configuration["Seed:DemoPassword"];
                if (!string.IsNullOrWhiteSpace(demoPassword))
                {
                    await DbSeeder.SeedDemoUsersAsync(
                        services.GetRequiredService<UserManager<ApplicationUser>>(),
                        demoPassword,
                        logger);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Preparing the database failed.");
                throw;
            }
        }

        // Configure HTTP request pipeline
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        await app.RunAsync();
    }
}
