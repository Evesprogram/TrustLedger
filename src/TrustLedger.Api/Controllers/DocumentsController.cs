using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrustLedger.Api.Dtos;
using TrustLedger.Core.Entities;
using TrustLedger.Core.Enums;
using TrustLedger.Core.Scoring;
using TrustLedger.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;

namespace TrustLedger.Api.Controllers;

[ApiController]
[Route("api")]
public class DocumentsController : ControllerBase
{
    private readonly TrustLedgerDbContext _db;
    private readonly ScoringService _scoring;

    public DocumentsController(TrustLedgerDbContext db, ScoringService scoring)
    {
        _db = db;
        _scoring = scoring;
    }

    [HttpPost("businesses/{businessId:guid}/documents")]
    public async Task<ActionResult<DocumentResponse>> Submit(Guid businessId, CreateDocumentRequest request)
    {
        if (!await _db.Businesses.AnyAsync(b => b.Id == businessId))
            return NotFound($"Business {businessId} not found.");

        var doc = new ComplianceDocument
        {
            BusinessId = businessId,
            Type = request.Type,
            ExpiresAt = request.ExpiresAt
        };

        _db.ComplianceDocuments.Add(doc);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetForBusiness), new { businessId }, ToResponse(doc));
    }

    [HttpGet("businesses/{businessId:guid}/documents")]
    public async Task<ActionResult<IEnumerable<DocumentResponse>>> GetForBusiness(Guid businessId)
    {
        var docs = await _db.ComplianceDocuments.AsNoTracking()
            .Where(d => d.BusinessId == businessId)
            .OrderBy(d => d.SubmittedAt)
            .ToListAsync();

        return Ok(docs.Select(ToResponse));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("documents/{id:guid}/verify")]
    public async Task<ActionResult<DocumentResponse>> Verify(Guid id)
    {
        var doc = await _db.ComplianceDocuments.FindAsync(id);
        if (doc is null) return NotFound();

        if (doc.Status != DocumentStatus.Pending)
            return Conflict($"Only pending documents can be verified. Current status: {doc.Status}.");

        if (doc.ExpiresAt is not null && doc.ExpiresAt < DateTime.UtcNow)
            return BadRequest("This document has already expired and cannot be verified.");

        doc.Status = DocumentStatus.Verified;
        doc.VerifiedAt = DateTime.UtcNow;

        var existingEvents = await _db.ScoreEvents
            .Where(e => e.BusinessId == doc.BusinessId)
            .ToListAsync();

        var scoreEvent = _scoring.ForDocumentVerified(doc, existingEvents);
        if (scoreEvent is not null)
            _db.ScoreEvents.Add(scoreEvent);

        await _db.SaveChangesAsync();
        return ToResponse(doc);
    }
    [Authorize(Roles = "Admin")]
    [HttpPatch("documents/{id:guid}/reject")]
    public async Task<ActionResult<DocumentResponse>> Reject(Guid id)
    {
        var doc = await _db.ComplianceDocuments.FindAsync(id);
        if (doc is null) return NotFound();

        if (doc.Status != DocumentStatus.Pending)
            return Conflict($"Only pending documents can be rejected. Current status: {doc.Status}.");

        doc.Status = DocumentStatus.Rejected;
        await _db.SaveChangesAsync();
        return ToResponse(doc);
    }

    private static DocumentResponse ToResponse(ComplianceDocument d) =>
        new(d.Id, d.BusinessId, d.Type.ToString(), d.Status.ToString(),
            d.SubmittedAt, d.VerifiedAt, d.ExpiresAt);
}