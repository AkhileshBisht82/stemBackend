using System;
using STEMApp.Core.Enums;

namespace STEMApp.Core.Entities
{
    public class ParentStudentRelationship : BaseEntity
    {
        public Guid ParentUserId { get; set; }
        public Guid StudentUserId { get; set; }
        public RelationshipStatus Status { get; set; } = RelationshipStatus.Pending;
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; }
    }
}
