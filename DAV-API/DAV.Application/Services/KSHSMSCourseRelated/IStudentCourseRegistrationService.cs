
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
namespace DAV.Application.Services
{
    // StudentRegistrationRequestDto.cs
    public interface IRegistrationService
    {
       
            Task<RegistrationResult> UpdateRegistrationAsync(StudentRegistrationRequestDto model);
          Task<List<RegistrationListItemDto>> GetAllRegistrationsAsync();
        Task<RegistrationDetailsDto> GetRegistrationDetailsAsync(int id);
        Task<bool> DeleteRegistrationAsync(int id);
        Task<RegistrationResult> RegisterStudentAsync(StudentRegistrationRequestDto model);
           // Task<RegistrationViewModel> GetRegistrationDataAsync();
            Task<List<CurriculumCourseDto>> GetCoursesByGradeLevelAsync(int gradeLevel);
            Task<List<SemesterDto>> GetAvailableSemestersAsync();
        Task<StudentCourseRegistrationDto> GetRegisteredCoursesWithDetailsAsync(int studentBioId, int semesterId);


    }
  
}
