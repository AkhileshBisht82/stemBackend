using STEM.Application;
using STEM.Domain;
namespace STEM.API;
/// <summary>Fail-closed boundary until validated ASP.NET Core Identity/OIDC claims are configured.</summary>
public sealed class AuthenticationNotConfiguredCurrentUser : ICurrentUser
{
    private static Exception NotConfigured() => new UnauthorizedAccessException("Authentication is not configured. Wire ICurrentUser to validated OIDC/ASP.NET Core Identity claims.");
    public Guid Id => throw NotConfigured();
    public Guid SchoolId => throw NotConfigured();
    public string DisplayName => throw NotConfigured();
    public UserRole Role => throw NotConfigured();
}
