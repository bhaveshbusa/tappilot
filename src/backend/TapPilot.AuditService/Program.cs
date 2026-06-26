using Microsoft.EntityFrameworkCore;
using TapPilot.AuditService.Consumers;
using TapPilot.AuditService.Data;
using TapPilot.AuditService.Services;
using TapPilot.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("AuditDb")
    ?? throw new InvalidOperationException("Connection string 'AuditDb' is not configured.");

builder.Services.AddDbContext<AuditDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<AuditRecorder>();

builder.AddTapPilotMassTransit(configurator =>
{
    configurator.AddConsumer<ApplicationSubmittedAuditConsumer>();
    configurator.AddConsumer<ApplicationApprovedAuditConsumer>();
    configurator.AddConsumer<ApplicationRejectedAuditConsumer>();
    configurator.AddConsumer<ApplicationReferredForManualReviewAuditConsumer>();
    configurator.AddConsumer<CardCreatedAuditConsumer>();
    configurator.AddConsumer<TransactionCapturedAuditConsumer>();
    configurator.AddConsumer<RewardPostedAuditConsumer>();
});

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AuditDbContext>("database");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AuditDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapDefaultEndpoints();
app.MapControllers();

app.Run();
