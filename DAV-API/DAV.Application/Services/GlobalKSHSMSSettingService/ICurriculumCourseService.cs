// ICurriculumCourseService.cs
using DAV.Application.Common;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Domain.Common.Pagination;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Services.GlobalKSHSMSSettingService
{
    public interface ICurriculumCourseService
    {
        Task<Page<CurriculumCourseDto>> GetPagedCoursesAsync(Pageable pageable);
        Task<CurriculumCourseDto> GetCourseByIdAsync(int id);
        Task<IEnumerable<CurriculumCourseDto>> GetCoursesByGradeAsync(int gradeLevel);
        Task<CurriculumCourseDto> CreateCourseAsync(CurriculumCourseDto courseDto);
        Task UpdateCourseAsync(CurriculumCourseDto courseDto);
        Task DeleteCourseAsync(int id);
        Task<IEnumerable<CurriculumCoursesByGradeDto>> GetCoursesGroupedByGradeAsync();
        Task BulkCreateCoursesAsync(int gradeLevel, List<string> subjectNames, List<int> creditHours);
        Task BulkUpdateCoursesAsync(List<CurriculumCourseDto> courseDtos);
    }

}