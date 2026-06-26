using Microsoft.EntityFrameworkCore;
using TapPilot.RewardsService.Consumers;
using TapPilot.RewardsService.Data;
using TapPilot.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("RewardsDb")
    ?? throw new InvalidOperationException("Connection string 'RewardsDb' is not configured.");

builder.Services.AddDbContext<RewardsDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.AddTapPilotMassTransit(configurator =>
{
    configurator.AddConsumer<TransactionCapturedConsumer>();
});

builder.Services.AddHealthChecks()
    .AddDbContextCheck<RewardsDbContext>("database");

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174",
                "http://localhost:5175")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<RewardsDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

app.MapDefaultEndpoints();
app.MapControllers();

app.Run();
