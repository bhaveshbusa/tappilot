using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TapPilot.ApplicationService.Data;
using TapPilot.ApplicationService.Domain;
using TapPilot.Contracts;
using TapPilot.Contracts.Events;

namespace TapPilot.ApplicationService.Controllers;

[ApiController]
[Route("applications")]
public sealed class ApplicationsController(
    ApplicationDbContext dbContext,
    IPublishEndpoint publishEndpoint) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateApplicationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreateApplicationResponse>> Create(
        [FromBody] CreateApplicationRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var now = DateTime.UtcNow;
        var correlationId = Guid.NewGuid();
        var application = new Application
        {
            Id = Guid.NewGuid(),
            CompanyName = request.CompanyName.Trim(),
            CompanyNumber = request.CompanyNumber.Trim(),
            MonthlyRevenue = request.MonthlyRevenue,
            RequestedCreditLimit = request.RequestedCreditLimit,
            CompanyAgeMonths = request.CompanyAgeMonths,
            Status = ApplicationStatus.Submitted,
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.Applications.Add(application);
        await dbContext.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(new ApplicationSubmitted
        {
            ApplicationId = application.Id,
            CorrelationId = correlationId,
            CompanyName = application.CompanyName,
            CompanyNumber = application.CompanyNumber,
            MonthlyRevenue = application.MonthlyRevenue,
            RequestedCreditLimit = application.RequestedCreditLimit,
            CompanyAgeMonths = application.CompanyAgeMonths,
            SubmittedAt = now
        }, cancellationToken);

        var response = new CreateApplicationResponse
        {
            ApplicationId = application.Id,
            Status = application.Status.ToString()
        };

        return CreatedAtAction(nameof(GetById), new { id = application.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApplicationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApplicationResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var application = await dbContext.Applications
            .AsNoTracking()
            .SingleOrDefaultAsync(entity => entity.Id == id, cancellationToken);

        if (application is null)
        {
            return NotFound();
        }

        return Ok(new ApplicationResponse
        {
            Id = application.Id,
            CompanyName = application.CompanyName,
            CompanyNumber = application.CompanyNumber,
            MonthlyRevenue = application.MonthlyRevenue,
            RequestedCreditLimit = application.RequestedCreditLimit,
            CompanyAgeMonths = application.CompanyAgeMonths,
            Status = application.Status.ToString(),
            CreatedAt = application.CreatedAt,
            UpdatedAt = application.UpdatedAt
        });
    }
}
