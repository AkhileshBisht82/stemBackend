using System;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// Grants a role a permission, capped at the widest scope that role may
    /// exercise for that permission (the actual assignment's scope, recorded on
    /// <see cref="UserRoleAssignment"/>, must never exceed this).
    /// </summary>
    public class RolePermission
    {
        public Guid RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public Guid PermissionId { get; set; }
        public Permission Permission { get; set; } = null!;
        public ScopeType MaxScope { get; set; }
    }
}
