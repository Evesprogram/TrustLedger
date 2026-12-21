using Microsoft.EntityFrameworkCore;
using TrustLedger.Core.Enums;
using TrustLedger.Core.Scoring;
using TrustLedger.Infrastructure.Data;

namespace TrustLedger.Api.Services;

public class DocumentExpiryService
{
    private readonly TrustLedgerDbContext _db;
    private readonly ScoringService _scoring;

    public DocumentExpiryService(TrustLedgerDbContext db, ScoringService scoring)
    {
        _db = db;
        _scoring = scoring;
    }

    public async Task ApplyExpiriesAsync(Guid businessId)
    {
        var now = DateTime.UtcNow;

        var expiredDocs = await _db.ComplianceDocuments
            .Where(d => d.BusinessId == businessId
                     && d.Status == DocumentStatus.Verified
                     && d.ExpiresAt != null
                     && d.ExpiresAt < now)
            .ToListAsync();

        if (expiredDocs.Count == 0) return;

        var existingEvents = await _db.ScoreEvents
            .Where(e => e.BusinessId == businessId)
            .ToListAsync();

        foreach (var doc in expiredDocs)
        {
            doc.Status = DocumentStatus.Expired;

            var scoreEvent = _scoring.ForDocumentExpired(doc, existingEvents);
            if (scoreEvent is not null)
            {
                _db.ScoreEvents.Add(scoreEvent);
                existingEvents.Add(scoreEvent);
            }
        }

        await _db.SaveChangesAsync();
    }
}
