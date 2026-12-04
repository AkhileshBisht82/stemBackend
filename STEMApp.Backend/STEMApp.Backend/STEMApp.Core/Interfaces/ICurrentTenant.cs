using System;

namespace STEMApp.Core.Interfaces
{
    /// <summary>
    /// Resolves the current caller's tenant (organization) context for use by
    /// EF Core global query filters and application services. Platform-level
    /// access that must see across tenants has to call
    /// <see cref="IsPlatformOverrideActive"/>-gated code paths explicitly; there
    /// is no silent/implicit way to bypass tenant filtering.
    /// </summary>
    public interface ICurrentTenant
    {
        /// <summary>The authenticated caller's organization id, or null for platform-level staff.</summary>
        Guid? OrganizationId { get; }

        /// <summary>
        /// True only when the caller has explicitly opted into a platform-wide
        /// (cross-tenant) operation via <see cref="EnterPlatformScope"/>. Must
        /// never be set implicitly from "no organization present".
        /// </summary>
        bool IsPlatformScopeActive { get; }

        /// <summary>
        /// Explicitly opts the current logical operation into cross-tenant
        /// (platform) visibility. Returns a disposable that restores normal
        /// tenant-scoped behavior when disposed. Callers must have the
        /// Platform-scope permission; this method itself does not authorize,
        /// it only toggles the query-filter bypass flag for already-authorized code.
        /// </summary>
        IDisposable EnterPlatformScope();
    }
}
