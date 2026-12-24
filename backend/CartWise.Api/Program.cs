using System.Reflection;
using System.Text;
using CartWise.Api.BackgroundJobs;
using CartWise.Api.Data;
using CartWise.Api.Entities;
using CartWise.Api.Middleware;
using CartWise.Api.Repositories;
using CartWise.Api.Services;
using CartWise.Api.Services.PriceProviders;
using CartWise.Api.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IPriceRepository, PriceRepository>();
builder.Services.AddScoped<IPriceHistoryRepository, PriceHistoryRepository>();
builder.Services.AddScoped<IAlertRepository, AlertRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IShoppingListRepository, ShoppingListRepository>();

builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IPriceService, PriceService>();
builder.Services.AddScoped<IShoppingListService, ShoppingListService>();
builder.Services.AddScoped<IAlertService, AlertService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

// Swap this one line to plug in a live price source later.
builder.Services.AddScoped<IPriceProvider, DatabasePriceProvider>();

builder.Services.AddScoped<PriceSnapshotJob>();
builder.Services.AddScoped<AlertCheckJob>();
builder.Services.AddHostedService<PriceMonitorWorker>();

// Stop at startup with a clear message if the signing key is missing or too short to be safe.
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();
if (Encoding.UTF8.GetByteCount(jwt.Key) < 32)
    throw new InvalidOperationException("Jwt:Key is missing or shorter than 32 bytes. Run scripts/set-jwt-key.ps1 once.");

builder.Services.AddSingleton(jwt);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Keep the short claim names ("sub", "role") instead of the long legacy .NET ones.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            NameClaimType = "name",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.FromSeconds(30) // the default would accept tokens 5 minutes after expiry
        };
    });
builder.Services.AddAuthorization();

// Browsers block calls between different origins (here :4200 and :5235) unless the API allows them.
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CartWise API",
        Version = "v1",
        Description = "Compares grocery prices across Indian quick commerce apps. Uses sample data."
    });

    // Show the /// comments from the code in the Swagger page.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));

    // Adds the "Authorize" button, so protected endpoints can be tested from the Swagger page.
    var bearerScheme = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the token from login, without the word Bearer.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    options.AddSecurityDefinition("Bearer", bearerScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearerScheme] = [] });
});

var app = builder.Build();

// First in the pipeline, so it catches errors from everything after it.
app.UseMiddleware<ErrorHandlingMiddleware>();

// Gives empty error responses, such as 401 and 403, the same JSON format as our other errors.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // On a developer machine, create/update the database and add sample data at startup.
    // In production, migrations should run as a separate deployment step instead.
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db);
        await AdminSeeder.SeedAsync(
            db,
            scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>(),
            app.Configuration.GetSection("AdminUser").Get<AdminUserSettings>());
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

// Not needed on a developer machine, where a redirect would break the browser's CORS check.
if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication(); // who are you? (reads the token)
app.UseAuthorization();  // are you allowed? (checks the role)

app.MapControllers();

app.Run();
