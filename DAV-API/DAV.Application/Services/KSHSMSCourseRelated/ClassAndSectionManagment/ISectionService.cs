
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
using DAV.Application.Common.ApiResponse;
namespace DAV.Application.Services
{
    public interface ISectionService
    {
        Task<List<SectionMinimalDto>> GetAllMinimalAsync();
        Task<List<SectionDto>> GetAllAsync();
        Task<SectionDto> GetByIdAsync(int id);
        Task<CreateSectionDto> CreateAsync(CreateSectionDto dto);
        Task<SectionDto> UpdateAsync(int id, SectionDto dto);
        Task<ApiResponse> DeleteAsync(int id);
        Task<List<SectionDto>> GetByClassAsync(int classId);
        Task<List<SectionDto>> GetBySemesterAsync(int semesterId);
        Task<List<SectionDto>> GetAvailableByGradeLevelAsync(int gradeLevel);

    }
}
