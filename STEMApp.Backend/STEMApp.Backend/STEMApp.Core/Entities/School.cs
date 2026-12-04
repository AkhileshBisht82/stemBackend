using System;
using System.Collections.Generic;

namespace STEMApp.Core.Entities
{
    /// <summary>
    /// A school/tenant managed by Admin/SuperAdmin. A SchoolAdmin is assigned to exactly
    /// one school and all their data access is scoped to it.
    /// </summary>
    public class School : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
