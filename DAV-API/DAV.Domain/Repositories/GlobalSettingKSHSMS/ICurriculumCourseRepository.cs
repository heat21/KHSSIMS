// ICurriculumCourseRepository.cs
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.GlobalSettingKSHSMS
{
    public interface ICurriculumCourseRepository
    {
        Task<CurriculumCourse> AddAsync(CurriculumCourse course);
        Task AddRangeAsync(IEnumerable<CurriculumCourse> courses);
        Task DeleteAsync(CurriculumCourse course);
        Task UpdateAsync(CurriculumCourse course);
        Task<IEnumerable<CurriculumCourse>> GetAllAsync();
        Task<CurriculumCourse> GetByIdAsync(int id);
        Task<IEnumerable<CurriculumCourse>> GetByGradeLevelAsync(int gradeLevel);
        Task<Page<CurriculumCourse>> GetPageable(Pageable pageable);
        Task UpdateRangeAsync(IEnumerable<CurriculumCourse> courses);
    }
}