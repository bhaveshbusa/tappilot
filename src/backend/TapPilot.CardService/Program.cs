using Microsoft.EntityFrameworkCore;
using TapPilot.CardService.Consumers;
using TapPilot.CardService.Data;
using TapPilot.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("CardDb")
    ?? throw new InvalidOperationException("Connection string 'CardDb' is not configured.");

builder.Services.AddDbContext<CardDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.AddTapPilotMassTransit(configurator =>
{
    configurator.AddConsumer<ApplicationApprovedConsumer>()
        .Endpoint(e => e.Name = "card-service-application-approved");
});

builder.Services.AddHealthChecks()
    .AddDbContextCheck<CardDbContext>("database");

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
    var dbContext = scope.ServiceProvider.GetRequiredService<CardDbContext>();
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
