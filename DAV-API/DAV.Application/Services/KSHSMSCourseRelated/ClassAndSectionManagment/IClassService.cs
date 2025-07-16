
// ICurriculumCourseService.cs
using DAV.Application.Common;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Domain.Common.Pagination;
using System.Collections.Generic;
using System.Threading.Tasks;
using DAV.Domain.Repositories;
using DAV.Domain.Models;
using DAV.Application.Dtos.KSHSMSCourseRelated.DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
using DAV.Domain.Common;
using DAV.Application.Common.ApiResponse;
namespace DAV.Application.Services
{
    public interface IClassService
    {
        Task<List<ClassDto>> GetAllAsync();
        Task<ClassDto> GetByIdAsync(int id);
        Task<ClassDto> CreateAsync(ClassDto dto);  // Changed
        Task<ClassDto> UpdateAsync(int id, ClassDto dto);  // Changed
        Task<ApiResponse> DeleteAsync(int id);  // Changed
        Task<List<ClassDto>> GetByGradeLevelAsync(GradeLevel gradeLevel);
    }
}
