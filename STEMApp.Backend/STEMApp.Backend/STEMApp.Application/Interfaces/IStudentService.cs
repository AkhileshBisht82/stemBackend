using STEMApp.Application.DTOs;
using static System.Net.Mime.MediaTypeNames;

using STEMApp.Application.DTOs;

namespace STEMApp.Core.Interfaces;

public interface IStudentService
{
    Task<StudentCourseDetailDto> GetCourseDetailForStudentAsync(Guid courseId, Guid userId);
    Task<IReadOnlyList<StudentCourseListItemDto>> GetCoursesByStudentIdAsync(Guid studentId);
}