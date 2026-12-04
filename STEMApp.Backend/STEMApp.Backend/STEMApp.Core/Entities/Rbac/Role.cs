using System;
using System.Collections.Generic;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// A data-driven role (not an enum). Rank determines relative seniority used
    /// by the escalation guard: a caller may only assign roles with a strictly
    /// lower Rank than their own highest role.
    /// </summary>
    public class Role
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Rank { get; set; }
        public bool IsSystem { get; set; }

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public ICollection<UserRoleAssignment> Assignments { get; set; } = new List<UserRoleAssignment>();
    }
}
