namespace Vgpt.Application;

public sealed record AuditWrite(string Stream, Guid? TenantId, Guid? ProjectId, Guid? ActorUserId, string ActorType, string Action, string ResourceType, string? ResourceId, string? Decision, string? Outcome, string? CorrelationId, Guid? RunId, Guid? SessionId, IReadOnlyDictionary<string, string?> SafeFields);
public interface IAuditWriter { Task WriteAsync(AuditWrite entry, CancellationToken cancellationToken = default); }
