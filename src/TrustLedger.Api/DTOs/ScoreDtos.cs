namespace TrustLedger.Api.Dtos;

public record ScoreResponse(
    Guid BusinessId,
    string BusinessName,
    int Score,
    int MaxScore,
    string Band,
    DateTime? LastChangedAt);

public record ScoreEventResponse(
    Guid Id,
    string RuleCode,
    int Points,
    int RunningTotal,
    string Reason,
    Guid? SourceId,
    DateTime CreatedAt);

