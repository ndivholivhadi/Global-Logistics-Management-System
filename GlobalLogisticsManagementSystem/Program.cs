using GlobalLogisticsManagementSystem.Data;
using GlobalLogisticsManagementSystem.DesignPatterns.Events;
using GlobalLogisticsManagementSystem.DesignPatterns.Repositories;
using GlobalLogisticsManagementSystem.DesignPatterns.Strategies;
using GlobalLogisticsManagementSystem.Models;
using GlobalLogisticsManagementSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GlobalLogisticsManagementSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // DATABASE
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            // ASP.NET CORE IDENTITY
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();


            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/Forbidden";
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
            });

            // REPOSITORY PATTERN 
            builder.Services.AddScoped<IClientRepository, ClientRepository>();
            builder.Services.AddScoped<IContractRepository, ContractRepository>();
            builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();
            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

            // SERVICES 
            builder.Services.AddScoped<ContractService>();
            builder.Services.AddScoped<NotificationService>();

            // STRATEGY PATTERN 
            builder.Services.AddScoped<ICurrencyConversionStrategy, StandardConversionStrategy>();

            // OBSERVER PATTERN
            builder.Services.AddScoped<IEventHandler<ContractExpiredEvent>, ContractExpiredLogger>();

            // SINGLETON PATTERN (CurrencyService) .
            builder.Services.AddHttpClient<CurrencyService>();
            // Override the Scoped registration above with Singleton for this specific use:
            builder.Services.AddSingleton<ICurrencyConversionStrategy, StandardConversionStrategy>();
            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();

            var app = builder.Build();

            // SEED ROLES AND DEFAULT LOGISTICS MANAGER ACCOUNT 
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                foreach (var role in new[] { "LogisticsManager", "Client" })
                {
                    if (!await roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new IdentityRole(role));
                }

                // Seed a default LogisticsManager account so you can log in on first run
                // Change these credentials after first deployment!
                var adminEmail = "admin@glms.local";
                var adminPassword = "Admin@1234";

                if (await userManager.FindByEmailAsync(adminEmail) == null)
                {
                    var admin = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        FullName = "System Admin",
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(admin, adminPassword);
                    if (result.Succeeded)
                        await userManager.AddToRoleAsync(admin, "LogisticsManager");
                }

            }

            // MIDDLEWARE PIPELINE
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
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
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.MapRazorPages();

            app.Run();
        }
    }

    // AI Assistance Reference:
    // ChatGPT (OpenAI, 2026) – helped with API implentation & UnitTest
    // Claude AI (Anthropic, 2026) – assisted with UI structure and MVC workflow
}
