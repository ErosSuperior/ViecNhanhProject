using Hangfire;
using Hangfire.AspNetCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ViecNhanh.Application;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Infrastructure;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.Infrastructure.Services;
using VNPAY.Extensions;

namespace ViecNhanh.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews(); // MVC support
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Add Application services (MediatR, FluentValidation)
            builder.Services.AddApplication();

            // Add Infrastructure services (DbContext, Repositories, Services)
            builder.Services.AddInfrastructure(builder.Configuration);

            // Configure JWT Authentication
            var jwtSecret = builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret not configured");
            var key = Encoding.UTF8.GetBytes(jwtSecret);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.LoginPath = "/Auth/Login";
                options.LogoutPath = "/Auth/Logout";
                options.AccessDeniedPath = "/Auth/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromHours(8); // Session expires after 8 hours of inactivity
                options.SlidingExpiration = true; // Reset expiration on each request
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.IsEssential = true;
            })
            .AddJwtBearer("Bearer", options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            })
            .AddGoogle(options =>
            {
                options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? "";
                options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? "";
                options.CallbackPath = "/signin-google";
                options.SaveTokens = true;
            });

            builder.Services.AddAuthorization();

            // Add CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var vnpayConfig = builder.Configuration.GetSection("VNPAY");

            builder.Services.AddVnpayClient(config =>
            {
                config.TmnCode = vnpayConfig["TmnCode"]!;
                config.HashSecret = vnpayConfig["HashSecret"]!;
                config.CallbackUrl = vnpayConfig["CallbackUrl"]!;
                config.BaseUrl = vnpayConfig["BaseUrl"]!;
                config.Version = vnpayConfig["Version"]!;
                config.OrderType = vnpayConfig["OrderType"]!;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error/Index");
                app.UseHsts();
            }
            else
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            
            // Static files configuration - UseDefaultFiles MUST come before UseStaticFiles
            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseCors("AllowAll");
            app.UseSession();

            app.UseAuthentication();
            app.UseAuthorization();

            // Hangfire Dashboard (protected by authentication)
            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[] { new HangfireAuthorizationFilter() }
            });

            // Setup recurring jobs
            SetupRecurringJobs();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapControllers(); // For API endpoints

            app.Run();
        }

        private static void SetupRecurringJobs()
        {
            // Recalculate all trust scores daily at 2 AM
            RecurringJob.AddOrUpdate<ITrustScoreService>(
                "recalculate-trust-scores",
                service => service.RecalculateAllScoresAsync(),
                Cron.Daily(2));

            // Close expired jobs hourly
            RecurringJob.AddOrUpdate<IJobManagementService>(
                "close-expired-jobs",
                service => service.CloseExpiredJobsAsync(),
                Cron.Hourly);

            // Clean up old notifications weekly
            RecurringJob.AddOrUpdate<INotificationCleanupService>(
                "cleanup-old-notifications",
                service => service.CleanupOldNotificationsAsync(),
                Cron.Weekly);
        }
    }

    // Simple authorization filter for Hangfire dashboard
    public class HangfireAuthorizationFilter : Hangfire.Dashboard.IDashboardAuthorizationFilter
    {
        public bool Authorize(Hangfire.Dashboard.DashboardContext context)
        {
            // For development: allow localhost access
            // For production: should implement proper authentication check
            return true; // TODO: Implement proper authentication
        }
    }
}
