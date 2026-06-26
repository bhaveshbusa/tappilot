using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TapPilot.Contracts;
using TapPilot.RewardsService.Data;

namespace TapPilot.RewardsService.Controllers;

[ApiController]
[Route("customers/{customerId:guid}/rewards")]
public sealed class CustomerRewardsController(RewardsDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RewardResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RewardResponse>>> GetByCustomerId(
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var rewards = await dbContext.Rewards
            .AsNoTracking()
            .Where(reward => reward.CustomerId == customerId)
            .OrderBy(reward => reward.PostedAt)
            .Select(reward => new RewardResponse
            {
                Id = reward.Id,
                TransactionId = reward.TransactionId,
                CustomerId = reward.CustomerId,
                Amount = reward.Amount,
                Currency = reward.Currency,
                PostedAt = reward.PostedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(rewards);
    }
}
