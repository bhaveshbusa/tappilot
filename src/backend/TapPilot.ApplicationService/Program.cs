using Microsoft.EntityFrameworkCore;
using TapPilot.ApplicationService.Data;
using TapPilot.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("ApplicationDb")
    ?? throw new InvalidOperationException("Connection string 'ApplicationDb' is not configured.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.AddTapPilotMassTransit(configurator =>
{
    configurator.AddConsumer<TapPilot.ApplicationService.Consumers.ApplicationApprovedConsumer>()
        .Endpoint(e => e.Name = "application-service-application-approved");
    configurator.AddConsumer<TapPilot.ApplicationService.Consumers.ApplicationRejectedConsumer>()
        .Endpoint(e => e.Name = "application-service-application-rejected");
    configurator.AddConsumer<TapPilot.ApplicationService.Consumers.ApplicationReferredForManualReviewConsumer>()
        .Endpoint(e => e.Name = "application-service-application-manual-review");
});

builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>("database");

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
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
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
