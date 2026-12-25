using System.Text.Json;
using Vgpt.Application;
using Vgpt.Domain;

namespace Vgpt.Infrastructure;

public sealed class AuditWriter(VgptDbContext db) : IAuditWriter
{
    private static readonly HashSet<string> AllowedActorTypes = new(StringComparer.Ordinal) { "human", "system", "service", "workload" };
    public async Task WriteAsync(AuditWrite entry, CancellationToken cancellationToken = default)
    {
        if (!AllowedActorTypes.Contains(entry.ActorType)) throw new ArgumentException("Unsupported audit actor category.", nameof(entry));
        var safePayload = AuditPayloadSanitizer.Serialize(entry.SafeFields);
        if (entry.Stream == "platform")
        {
            db.PlatformAuditEvents.Add(new PlatformAuditEvent { Id=Guid.NewGuid(), ActorUserId=entry.ActorUserId, ActorType=entry.ActorType, Action=entry.Action, ResourceType=entry.ResourceType, ResourceId=entry.ResourceId, TargetTenantId=entry.TenantId, Decision=entry.Decision, Outcome=entry.Outcome, CorrelationId=entry.CorrelationId, SafePayload=safePayload, OccurredAt=DateTimeOffset.UtcNow });
        }
        else if (entry.Stream == "tenant" && entry.TenantId is not null)
        {
            db.AuditEvents.Add(new AuditEvent { Id=Guid.NewGuid(), TenantId=entry.TenantId.Value, ProjectId=entry.ProjectId, ActorUserId=entry.ActorUserId, ActorType=entry.ActorType, Action=entry.Action, ResourceType=entry.ResourceType, ResourceId=entry.ResourceId, Decision=entry.Decision, Outcome=entry.Outcome, CorrelationId=entry.CorrelationId, RunId=entry.RunId, SessionId=entry.SessionId, SafePayload=safePayload, OccurredAt=DateTimeOffset.UtcNow });
        }
        else throw new ArgumentException("Audit stream and scope are inconsistent.", nameof(entry));
        await db.SaveChangesAsync(cancellationToken);
    }
}

public static class AuditPayloadSanitizer
{
    public static string Serialize(IReadOnlyDictionary<string, string?> fields)
    {
        var payload = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var (key, value) in fields)
        {
            if (value is null) continue;
            var allowed = key switch
            {
                "category" => value == "authentication_authorization",
                "source" => value == "api",
                "reasonCode" => System.Text.RegularExpressions.Regex.IsMatch(value, "^http_[1-5][0-9]{2}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant),
                "resultCode" => System.Text.RegularExpressions.Regex.IsMatch(value, "^[a-z0-9_]{1,64}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant),
                "scopeType" => value is "platform" or "tenant" or "project" or "resource",
                "effect" => value is "allow" or "deny",
                "permissionKey" => System.Text.RegularExpressions.Regex.IsMatch(value, "^[a-z][a-z0-9_.-]{1,127}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant),
                "tenantId" or "projectId" or "roleId" or "targetUserId" => Guid.TryParseExact(value, "D", out _),
                _ => false
            };
            if (allowed) payload[key] = value;
        }
        return JsonSerializer.Serialize(payload);
    }
}
