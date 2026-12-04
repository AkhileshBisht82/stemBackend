using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Enums;
using STEMApp.Core.Interfaces;

namespace STEMApp.Application.Services
{
    public class ParentRelationshipService : IParentRelationshipService
    {
        private readonly IUnitOfWork _uow;
        private readonly IEmailSender _emailSender;

        public ParentRelationshipService(IUnitOfWork uow, IEmailSender emailSender)
        {
            _uow = uow;
            _emailSender = emailSender;
        }

        public async Task<ParentLinkRequestResponseDto> RequestLinkAsync(Guid parentUserId, ParentLinkRequestDto request)
        {
            var parent = await _uow.Users.GetByIdAsync(parentUserId)
                ?? throw new KeyNotFoundException("Parent account not found.");
            if (parent.Role != UserRole.Parent)
                throw new InvalidOperationException("Only parent accounts can request a link.");

            var students = await _uow.Users.FindAsync(u => u.Email.ToLower() == request.StudentEmail.ToLower());
            var student = students.FirstOrDefault()
                ?? throw new KeyNotFoundException("No student account found with that email.");
            if (student.Role != UserRole.Student)
                throw new InvalidOperationException("The specified account is not a student account.");

            if (student.ParentId.HasValue && student.ParentId != parent.Id)
                throw new InvalidOperationException("This student is already linked to a parent.");

            var existingRelationships = await _uow.ParentStudentRelationships.FindAsync(
                r => r.ParentUserId == parent.Id && r.StudentUserId == student.Id);
            var relationship = existingRelationships.FirstOrDefault();

            if (relationship != null && relationship.Status == RelationshipStatus.Active)
                throw new InvalidOperationException("This student is already linked to this parent.");

            if (relationship != null && relationship.Status == RelationshipStatus.Pending)
                throw new InvalidOperationException("A link request is already pending for this student.");

            if (relationship == null)
            {
                relationship = new ParentStudentRelationship
                {
                    ParentUserId = parent.Id,
                    StudentUserId = student.Id,
                    Status = RelationshipStatus.Pending,
                    RequestedAt = DateTime.UtcNow
                };
                await _uow.ParentStudentRelationships.AddAsync(relationship);
            }
            else
            {
                relationship.Status = RelationshipStatus.Pending;
                relationship.RequestedAt = DateTime.UtcNow;
                relationship.RespondedAt = null;
                await _uow.ParentStudentRelationships.UpdateAsync(relationship);
            }

            await _uow.SaveChangesAsync();
            await _emailSender.SendParentLinkRequestAsync(student.Email, student.FullName, parent.FullName);

            return ToResponseDto(relationship, student);
        }

        public async Task<IReadOnlyList<ParentLinkRequestResponseDto>> GetPendingRequestsForStudentAsync(Guid studentUserId)
        {
            var pending = await _uow.ParentStudentRelationships.FindAsync(
                r => r.StudentUserId == studentUserId && r.Status == RelationshipStatus.Pending);

            var result = new List<ParentLinkRequestResponseDto>();
            foreach (var relationship in pending)
            {
                var student = await _uow.Users.GetByIdAsync(relationship.StudentUserId);
                if (student != null)
                    result.Add(ToResponseDto(relationship, student));
            }

            return result;
        }

        public async Task<ParentLinkRequestResponseDto> RespondToRequestAsync(Guid studentUserId, Guid requestId, RespondToParentLinkRequest request)
        {
            var relationship = await _uow.ParentStudentRelationships.GetByIdAsync(requestId)
                ?? throw new KeyNotFoundException("Link request not found.");
            if (relationship.StudentUserId != studentUserId)
                throw new InvalidOperationException("You are not authorized to respond to this request.");
            if (relationship.Status != RelationshipStatus.Pending)
                throw new InvalidOperationException("This request has already been responded to.");

            var student = await _uow.Users.GetByIdAsync(studentUserId)
                ?? throw new KeyNotFoundException("Student account not found.");

            relationship.Status = request.Accept ? RelationshipStatus.Active : RelationshipStatus.Rejected;
            relationship.RespondedAt = DateTime.UtcNow;
            await _uow.ParentStudentRelationships.UpdateAsync(relationship);

            if (request.Accept)
            {
                student.ParentId = relationship.ParentUserId;
                student.ParentalConsentGiven = true;
                await _uow.Users.UpdateAsync(student);
            }

            await _uow.SaveChangesAsync();

            return ToResponseDto(relationship, student);
        }

        public async Task<IReadOnlyList<ChildSummaryDto>> GetChildrenAsync(Guid parentUserId)
        {
            var relationships = await _uow.ParentStudentRelationships.FindAsync(
                r => r.ParentUserId == parentUserId && r.Status == RelationshipStatus.Active);

            var result = new List<ChildSummaryDto>();
            foreach (var relationship in relationships)
            {
                var student = await _uow.Users.GetByIdAsync(relationship.StudentUserId);
                if (student == null)
                    continue;

                result.Add(new ChildSummaryDto
                {
                    Id = student.Id,
                    FullName = student.FullName,
                    Email = student.Email,
                    Status = relationship.Status
                });
            }

            return result;
        }

        private static ParentLinkRequestResponseDto ToResponseDto(ParentStudentRelationship relationship, User student)
        {
            return new ParentLinkRequestResponseDto
            {
                Id = relationship.Id,
                ParentUserId = relationship.ParentUserId,
                StudentUserId = relationship.StudentUserId,
                StudentFullName = student.FullName,
                StudentEmail = student.Email,
                Status = relationship.Status,
                RequestedAt = relationship.RequestedAt,
                RespondedAt = relationship.RespondedAt
            };
        }
    }
}
