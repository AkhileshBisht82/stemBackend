using STEMApp.Application.Interfaces;
using STEMApp.Core.Entities;
using STEMApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace STEMApp.Application.DTOs
{
    public class AssignmentService : IAssignmentService
    {
        private readonly IUnitOfWork _uow;
        public AssignmentService(IUnitOfWork uow) => _uow = uow;

        public async Task<AssignmentDto?> CreateAsync(Guid lessonId, CreateAssignmentRequest request)
        {
            if (await _uow.Lessons.GetByIdAsync(lessonId) == null) return null;

            var assignment = new Assignment
            {
                LessonId = lessonId,
                Title = request.Title,
                Description = request.Description,
                DueDate = request.DueDate,
                MaxScore = request.MaxScore
            };

            await _uow.Assignments.AddAsync(assignment);
            await _uow.SaveChangesAsync();
            return Map(assignment);
        }

        public async Task<IReadOnlyList<AssignmentDto>> GetByLessonIdAsync(Guid lessonId)
        {
            var items = await _uow.Assignments.FindAsync(a => a.LessonId == lessonId);
            return items.OrderBy(a => a.DueDate).Select(Map).ToList();
        }

        private static AssignmentDto Map(Assignment a) =>
            new(a.Id, a.LessonId, a.Title, a.Description, a.DueDate, a.MaxScore);
    }
}
