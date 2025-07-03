
// ICurriculumCourseService.cs
using DAV.Application.Common;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Domain.Common.Pagination;
using System.Collections.Generic;
using System.Threading.Tasks;
using DAV.Domain.Models;

namespace DAV.Application.Services
{
    // StudentRegistrationRequestDto.cs
    public interface IRegistrationService
    {

     
            Task<RegistrationResult> RegisterStudentAsync(StudentRegistrationRequestDto model);
            Task<RegistrationViewModel> GetRegistrationDataAsync();
            Task<List<CurriculumCourseDto>> GetCoursesByGradeLevelAsync(int gradeLevel);
        


    }

}
