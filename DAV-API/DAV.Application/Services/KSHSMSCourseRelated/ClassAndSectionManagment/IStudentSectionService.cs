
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
    public interface IStudentSectionService
    {
    
            Task<List<StudentSectionDto>> GetByStudentAsync(int studentBioId);
            Task<List<StudentSectionDto>> GetBySectionAsync(int sectionId);
            Task<StudentSectionDto> EnrollStudentAsync(StudentSectionDto dto);
            Task<StudentSectionDto> TransferStudentAsync(int id, StudentSectionDto dto);
            Task<ApiResponse> GraduateStudentAsync(int id);
        
    }
}