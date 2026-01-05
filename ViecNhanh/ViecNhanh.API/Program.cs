using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ViecNhanh.Application.Features.Auth.Login;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.Infrastructure.Repositories;
using ViecNhanh.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// DATABASE
// ============================================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString), mySqlOptions =>
    {
        mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
        mySqlOptions.CommandTimeout(30);
    });
});

// ============================================================
// MEDIATRAND VALIDATION
// ============================================================
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(LoginQuery).Assembly);
});

builder.Services.AddAutoMapper(typeof(LoginQuery).Assembly);

// ============================================================
// REPOSITORIES
// ============================================================
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJobRepository>(sp =>
{
    var context = sp.GetRequiredService<AppDbContext>();
    return new JobRepository(context, connectionString);
});
builder.Services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();

// ============================================================
// SERVICES
// ============================================================
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IOtpService, OtpService>();

// ============================================================
// AUTHENTICATION & AUTHORIZATION
// ============================================================
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("JWT Secret not configured");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ============================================================
// CORS
// ============================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ============================================================
// CONTROLLERS & RAZOR PAGES
// ============================================================
builder.Services.AddControllers();

// Configure routing to use lowercase URLs
builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

// Razor Pages Configuration
builder.Services.AddRazorPages(options =>
{
    // Root directory for Razor Pages (default is /Pages)
    options.RootDirectory = "/Pages";
    
    // Conventions
    options.Conventions.AuthorizeFolder("/Admin");
    options.Conventions.AllowAnonymousToPage("/Auth/Login");
    options.Conventions.AllowAnonymousToPage("/Auth/Register");
    options.Conventions.AllowAnonymousToPage("/Index");
    
    // Page routing conventions
    options.Conventions.AddPageRoute("/Index", "");
    options.Conventions.AddPageRoute("/Jobs/Index", "/jobs");
    // Note: /Auth/Login and /Auth/Register are automatically available at /Auth/Login and /Auth/Register
    // To use lowercase URLs, access them directly or configure global lowercase routing
});

// Antiforgery configuration
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = "__RequestVerificationToken";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// ============================================================
// SIGNALR (for real-time notifications)
// ============================================================
builder.Services.AddSignalR();

// ============================================================
// LOGGING
// ============================================================
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// ============================================================
// BUILD APP
// ============================================================
var app = builder.Build();

// ============================================================
// MIDDLEWARE PIPELINE
// ============================================================
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapRazorPages();

// ============================================================
// RUN
// ============================================================
app.Run();
