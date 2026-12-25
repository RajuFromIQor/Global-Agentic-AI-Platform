namespace Vgpt.Domain;

public sealed class Tenant { public Guid Id { get; set; } public required string Name { get; set; } public string Status { get; set; } = "active"; public DateTimeOffset CreatedAt { get; set; } public DateTimeOffset UpdatedAt { get; set; } }
public sealed class User { public Guid Id { get; set; } public required string IdentityIssuer { get; set; } public required string IdentitySubject { get; set; } public string? DisplayName { get; set; } public string? Email { get; set; } public string Status { get; set; } = "active"; public DateTimeOffset CreatedAt { get; set; } public DateTimeOffset UpdatedAt { get; set; } }
public sealed class DevelopmentUserCredential { public Guid UserId { get; set; } public required string Username { get; set; } public required string UsernameNormalized { get; set; } public required string EmailNormalized { get; set; } public required string PasswordHash { get; set; } public DateTimeOffset CreatedAt { get; set; } }
public sealed class Role { public Guid Id { get; set; } public required string Name { get; set; } public required string Scope { get; set; } public string? Description { get; set; } }
public sealed class PermissionDefinition { public required string PermissionKey { get; set; } public int Version { get; set; } = 1; public required string ResourceType { get; set; } public required string Action { get; set; } public string[] CompatibleScopes { get; set; } = []; public bool IsEnabled { get; set; } = true; public bool RequiresHumanApproval { get; set; } public required string Description { get; set; } }
public sealed class TenantMembership { public Guid Id { get; set; } public Guid TenantId { get; set; } public Guid UserId { get; set; } public string Status { get; set; } = "active"; public DateTimeOffset CreatedAt { get; set; } }
public sealed class TenantMembershipRole { public Guid TenantId { get; set; } public Guid MembershipId { get; set; } public Guid RoleId { get; set; } public string RoleScope { get; set; } = "tenant"; public DateTimeOffset AssignedAt { get; set; } public Guid? AssignedByUserId { get; set; } }
public sealed class Project { public Guid Id { get; set; } public Guid TenantId { get; set; } public required string Name { get; set; } public string? Description { get; set; } public string? ProjectType { get; set; } public string[] TechnologyStack { get; set; } = []; public string? Environment { get; set; } public string Status { get; set; } = "draft"; public Guid? CreatedByUserId { get; set; } public DateTimeOffset CreatedAt { get; set; } public DateTimeOffset UpdatedAt { get; set; } public DateTimeOffset? ArchivedAt { get; set; } }
public sealed class ProjectMembership { public Guid Id { get; set; } public Guid TenantId { get; set; } public Guid ProjectId { get; set; } public Guid UserId { get; set; } public string Status { get; set; } = "active"; public DateTimeOffset CreatedAt { get; set; } }
public sealed class ProjectMembershipRole { public Guid TenantId { get; set; } public Guid ProjectId { get; set; } public Guid MembershipId { get; set; } public Guid RoleId { get; set; } public string RoleScope { get; set; } = "project"; public DateTimeOffset AssignedAt { get; set; } public Guid? AssignedByUserId { get; set; } }
public sealed class PlatformRoleAssignment { public Guid UserId { get; set; } public Guid RoleId { get; set; } public string RoleScope { get; set; } = "platform"; public Guid? AssignedByUserId { get; set; } public DateTimeOffset AssignedAt { get; set; } }
public sealed class RolePermissionGrant { public Guid Id { get; set; } public Guid RoleId { get; set; } public required string RoleScope { get; set; } public required string PermissionKey { get; set; } public int DefinitionVersion { get; set; } = 1; public required string Effect { get; set; } public required string ScopeType { get; set; } public Guid? TenantId { get; set; } public Guid? ProjectId { get; set; } public string? ResourceType { get; set; } public string? ResourceId { get; set; } public Guid? GrantedByUserId { get; set; } public DateTimeOffset GrantedAt { get; set; } public Guid? RevokedByUserId { get; set; } public DateTimeOffset? RevokedAt { get; set; } }
public sealed class AuditEvent { public Guid Id { get; set; } public Guid TenantId { get; set; } public Guid? ProjectId { get; set; } public Guid? ActorUserId { get; set; } public required string ActorType { get; set; } public required string Action { get; set; } public required string ResourceType { get; set; } public string? ResourceId { get; set; } public string? Decision { get; set; } public string? Outcome { get; set; } public string? CorrelationId { get; set; } public Guid? RunId { get; set; } public Guid? SessionId { get; set; } public string SafePayload { get; set; } = "{}"; public DateTimeOffset OccurredAt { get; set; } }
public sealed class PlatformAuditEvent { public Guid Id { get; set; } public Guid? ActorUserId { get; set; } public required string ActorType { get; set; } public required string Action { get; set; } public required string ResourceType { get; set; } public string? ResourceId { get; set; } public Guid? TargetTenantId { get; set; } public string? Decision { get; set; } public string? Outcome { get; set; } public string? CorrelationId { get; set; } public string SafePayload { get; set; } = "{}"; public DateTimeOffset OccurredAt { get; set; } }

public sealed class ApprovalRequest
{
    public Guid Id { get; set; }
    public Guid RequesterUserId { get; set; }
    public Guid? TargetUserId { get; set; }
    public string ActionKey { get; set; } = "";
    public string ScopeType { get; set; } = "";
    public Guid? TenantId { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? RoleId { get; set; }
    public string? PermissionKey { get; set; }
    public int? DefinitionVersion { get; set; }
    public string? Effect { get; set; }
    public Guid? GrantId { get; set; }
    public string Status { get; set; } = "pending";
    public string RequestReason { get; set; } = "";
    public DateTimeOffset RequestedAt { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? DecidedAt { get; set; }
    public string? DecisionReason { get; set; }
    public string CorrelationId { get; set; } = "";
    public DateTimeOffset? ExecutedAt { get; set; }
}

public sealed class ApprovalReview
{
    public Guid Id { get; set; }
    public Guid ApprovalRequestId { get; set; }
    public Guid ReviewerUserId { get; set; }
    public string Decision { get; set; } = "";
    public string? Reason { get; set; }
    public DateTimeOffset DecidedAt { get; set; }
    public string CorrelationId { get; set; } = "";
}

public sealed class ApprovalReviewerAssignment
{
    public Guid ApprovalRequestId { get; set; }
    public Guid ReviewerUserId { get; set; }
    public DateTimeOffset AssignedAt { get; set; }
}
