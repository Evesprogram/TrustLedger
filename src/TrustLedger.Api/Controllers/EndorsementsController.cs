using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrustLedger.Api.Dtos;
using TrustLedger.Core.Entities;
using TrustLedger.Core.Scoring;
using TrustLedger.Infrastructure.Data;

namespace TrustLedger.Api.Controllers;

[ApiController]
[Route("api/businesses/{businessId:guid}/endorsements")]
public class EndorsementsController : ControllerBase
{
    private readonly TrustLedgerDbContext _db;
    private readonly ScoringService _scoring;

    public EndorsementsController(TrustLedgerDbContext db, ScoringService scoring)
    {
        _db = db;
        _scoring = scoring;
    }

    [HttpPost]
    public async Task<ActionResult<EndorsementResponse>> Add(Guid businessId, CreateEndorsementRequest request)
    {
        if (!await _db.Businesses.AnyAsync(b => b.Id == businessId))
            return NotFound($"Business {businessId} not found.");

        var previousCount = await _db.Endorsements
            .CountAsync(e => e.BusinessId == businessId && e.EndorserType == request.EndorserType);

        var endorsement = new Endorsement
        {
            BusinessId = businessId,
            EndorserType = request.EndorserType,
            Rating = request.Rating,
            Comment = request.Comment?.Trim()
        };

        _db.Endorsements.Add(endorsement);
        _db.ScoreEvents.Add(_scoring.ForEndorsement(endorsement, previousCount));
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { businessId }, ToResponse(endorsement));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EndorsementResponse>>> GetAll(Guid businessId)
    {
        var endorsements = await _db.Endorsements.AsNoTracking()
            .Where(e => e.BusinessId == businessId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();

        return Ok(endorsements.Select(ToResponse));
    }

    private static EndorsementResponse ToResponse(Endorsement e) =>
        new(e.Id, e.BusinessId, e.EndorserType.ToString(), e.Rating, e.Comment, e.CreatedAt);
}