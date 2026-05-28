using Microsoft.EntityFrameworkCore;
using Zk.Data;
using Zk.Server.Services;

namespace Zk.Server;

public partial class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        #region Services

        builder.Services.AddOpenApi();
        builder.Services.AddDbContext<ZkDataContext>(options =>
        {
            options.UseNpgsql(
                builder.Configuration.GetConnectionString("ZkDataContext") ??
                throw new InvalidOperationException("give the password"),
                b => { b.MigrationsAssembly("Zk.Data"); });
        });
        builder.Services.AddScoped<AccountsService>();
        builder.Services.AddControllers();

        #endregion

        WebApplication app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        var summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        app.MapGet("/weatherforecast", () =>
            {
                var forecast = Enumerable.Range(1, 5).Select(index =>
                        new WeatherForecast
                        (
                            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                            Random.Shared.Next(-20, 55),
                            summaries[Random.Shared.Next(summaries.Length)]
                        ))
                    .ToArray();
                return forecast;
            })
            .WithName("GetWeatherForecast");

        app.Run();
    }
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}