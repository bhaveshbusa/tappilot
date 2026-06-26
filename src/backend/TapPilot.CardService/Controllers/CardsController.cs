using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TapPilot.CardService.Data;
using TapPilot.CardService.Domain;
using TapPilot.Contracts;
using TapPilot.Contracts.Events;

namespace TapPilot.CardService.Controllers;

[ApiController]
[Route("customers/{customerId:guid}/cards")]
public sealed class CustomerCardsController(CardDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CardResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CardResponse>>> GetByCustomerId(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var cards = await dbContext.Cards
            .AsNoTracking()
            .Where(card => card.CustomerId == customerId)
            .OrderBy(card => card.CreatedAt)
            .Select(card => new CardResponse
            {
                Id = card.Id,
                ApplicationId = card.ApplicationId,
                CustomerId = card.CustomerId,
                CreatedAt = card.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(cards);
    }
}

[ApiController]
[Route("cards")]
public sealed class CardsController(
    CardDbContext dbContext,
    IPublishEndpoint publishEndpoint) : ControllerBase
{
    [HttpPost("{cardId:guid}/transactions/simulate")]
    [ProducesResponseType(typeof(SimulateTransactionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SimulateTransactionResponse>> SimulateTransaction(
        Guid cardId,
        [FromBody] SimulateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var card = await dbContext.Cards
            .AsNoTracking()
            .SingleOrDefaultAsync(entity => entity.Id == cardId, cancellationToken);

        if (card is null)
        {
            return NotFound();
        }

        var capturedAt = DateTime.UtcNow;
        var correlationId = Guid.NewGuid();
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            CardId = card.Id,
            ApplicationId = card.ApplicationId,
            CustomerId = card.CustomerId,
            MerchantName = request.MerchantName.Trim(),
            Amount = request.Amount,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            CapturedAt = capturedAt
        };

        dbContext.Transactions.Add(transaction);
        await dbContext.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(new TransactionCaptured
        {
            TransactionId = transaction.Id,
            CardId = transaction.CardId,
            ApplicationId = transaction.ApplicationId,
            CustomerId = transaction.CustomerId,
            MerchantName = transaction.MerchantName,
            Amount = transaction.Amount,
            Currency = transaction.Currency,
            CorrelationId = correlationId,
            CapturedAt = capturedAt
        }, cancellationToken);

        var response = new SimulateTransactionResponse
        {
            TransactionId = transaction.Id,
            CardId = transaction.CardId,
            MerchantName = transaction.MerchantName,
            Amount = transaction.Amount,
            Currency = transaction.Currency,
            CapturedAt = capturedAt
        };

        return Created($"/customers/{card.CustomerId}/cards", response);
    }
}
