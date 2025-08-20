using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Services;
using Server.Validation;
using FluentValidation;
using Server.DTOs;
using System.Text.Json.Serialization;   // <-- добавили

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("packages"));
builder.Services.AddScoped<IPackageService, PackageService>();

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Validation
builder.Services.AddValidatorsFromAssemblyContaining<CreatePackageRequestValidator>();

// CORS for Vite dev server
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("dev", p => p
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .WithOrigins("http://localhost:5173"));
});

var app = builder.Build();

// Seed data (optional)
using (var scope = app.Services.CreateScope())
{
    var seeder = new SeedData(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    seeder.Seed();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("dev");
app.MapControllers();

app.Run();
