using System;
using System.Collections.Generic;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// A permission code in "resource.action" format (e.g. "users.delete").
    /// Scope is intentionally not part of the code; it is evaluated separately
    /// via <see cref="RolePermission.MaxScope"/> and resource-based scope checks.
    /// </summary>
    public class Permission
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();

        /// <summary>Stable code, e.g. "users.delete". Used as the upsert key for seeding.</summary>
        public string Code { get; set; } = string.Empty;
        public string Resource { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
