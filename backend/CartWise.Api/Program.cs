using System.Reflection;
using CartWise.Api.Data;
using CartWise.Api.Middleware;
using CartWise.Api.Repositories;
using CartWise.Api.Services;
using CartWise.Api.Services.PriceProviders;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IPriceRepository, PriceRepository>();

builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IPriceService, PriceService>();

// Swap this one line to plug in a live price source later.
builder.Services.AddScoped<IPriceProvider, DatabasePriceProvider>();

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
});

var app = builder.Build();

// First in the pipeline, so it catches errors from everything after it.
app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    // On a developer machine, create/update the database and add sample data at startup.
    // In production, migrations should run as a separate deployment step instead.
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db);
    }

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
