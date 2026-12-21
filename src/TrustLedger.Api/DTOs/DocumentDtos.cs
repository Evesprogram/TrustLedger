using System.ComponentModel.DataAnnotations;
using TrustLedger.Core.Enums;

namespace TrustLedger.Api.Dtos;

public record CreateDocumentRequest(
    [Required] DocumentType Type,
    DateTime? ExpiresAt);

public record DocumentResponse(
    Guid Id,
    Guid BusinessId,
    string Type,
    string Status,
    DateTime SubmittedAt,
    DateTime? VerifiedAt,
    DateTime? ExpiresAt);