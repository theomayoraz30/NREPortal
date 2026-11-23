using Microsoft.EntityFrameworkCore;
using NREPortal.API.Business.Interfaces;
using NREPortal.API.Business.Services;
using NREPortal.DAL;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// The API is the only executable that talks directly to the database (an embedded SQLite file).
builder.Services.AddDbContext<NREPortalContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Business services are registered behind interfaces so controllers only
// coordinate HTTP concerns.
builder.Services.AddScoped<INreService, NreService>();
builder.Services.AddScoped<IPvProductionService, PvProductionService>();
builder.Services.AddScoped<IRegistrationNumberService, RegistrationNumberService>();
builder.Services.AddScoped<IPrivateInstallationService, PrivateInstallationService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// The SQLite file is created and migrated when the API starts, so no separate migration step is needed.
using (var scope = app.Services.CreateScope())
{
    // SQLite creates the file but not its folder (e.g. /home/data on Azure App Service).
    var dataSource = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(
        builder.Configuration.GetConnectionString("DefaultConnection")).DataSource;
    var folder = Path.GetDirectoryName(Path.GetFullPath(dataSource));
    if (!string.IsNullOrEmpty(folder))
    {
        Directory.CreateDirectory(folder);
    }

    scope.ServiceProvider.GetRequiredService<NREPortalContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
