using Microsoft.EntityFrameworkCore;
using TapPilot.DecisionEngineService.Consumers;
using TapPilot.DecisionEngineService.Data;
using TapPilot.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

var connectionString = builder.Configuration.GetConnectionString("DecisionDb")
    ?? throw new InvalidOperationException("Connection string 'DecisionDb' is not configured.");

builder.Services.AddDbContext<DecisionDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.AddTapPilotMassTransit(configurator =>
{
    configurator.AddConsumer<ApplicationSubmittedConsumer>();
});

var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DecisionDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

await host.RunAsync();
