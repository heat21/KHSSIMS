// CurriculumCourseService.cs
using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Application.Services.GlobalKSHSMSSettingService
{
    public class CurriculumCourseService : ICurriculumCourseService
    {
        private readonly ICurriculumCourseRepository _repository;
        private readonly IMapper _mapper;

        public CurriculumCourseService(ICurriculumCourseRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<Page<CurriculumCourseDto>> GetPagedCoursesAsync(Pageable pageable)
        {
            var coursesPage = await _repository.GetPageable(pageable);
            return _mapper.Map<Page<CurriculumCourseDto>>(coursesPage);
        }

        public async Task<CurriculumCourseDto> GetCourseByIdAsync(int id)
        {
            var course = await _repository.GetByIdAsync(id);
            return _mapper.Map<CurriculumCourseDto>(course);
        }

        public async Task<IEnumerable<CurriculumCourseDto>> GetCoursesByGradeAsync(int gradeLevel)
        {
            var courses = await _repository.GetByGradeLevelAsync(gradeLevel);
            return _mapper.Map<IEnumerable<CurriculumCourseDto>>(courses);
        }

        public async Task<CurriculumCourseDto> CreateCourseAsync(CurriculumCourseDto courseDto)
        {
            var course = _mapper.Map<CurriculumCourse>(courseDto);
            var createdCourse = await _repository.AddAsync(course);
            return _mapper.Map<CurriculumCourseDto>(createdCourse);
        }

        public async Task UpdateCourseAsync(CurriculumCourseDto courseDto)
        {
            var course = _mapper.Map<CurriculumCourse>(courseDto);
            await _repository.UpdateAsync(course);
        }

        public async Task DeleteCourseAsync(int id)
        {
            var course = await _repository.GetByIdAsync(id);
            if (course == null) throw new KeyNotFoundException("Course not found");
            await _repository.DeleteAsync(course);
        }
        public async Task BulkUpdateCoursesAsync(List<CurriculumCourseDto> courseDtos)
        {
            var courses = _mapper.Map<List<CurriculumCourse>>(courseDtos);
            await _repository.UpdateRangeAsync(courses);
        }
        public async Task<IEnumerable<CurriculumCoursesByGradeDto>> GetCoursesGroupedByGradeAsync()
        {
            var allCourses = await _repository.GetAllAsync();
            return allCourses
                .GroupBy(c => c.GradeLevel)
                .Select(g => new CurriculumCoursesByGradeDto
                {
                    GradeLevel = g.Key,
                    Courses = _mapper.Map<List<CurriculumCourseDto>>(g.ToList())
                })
                .OrderBy(g => g.GradeLevel);
        }

        public async Task BulkCreateCoursesAsync(int gradeLevel, List<string> subjectNames, List<int> periodAllotments)
        {
            if (subjectNames == null || periodAllotments == null)
                throw new ArgumentNullException("Subject names and period allotments cannot be null");

            if (subjectNames.Count != periodAllotments.Count)
                throw new ArgumentException("The number of subject names must match the number of period allotments.");

            // Validate each period allotment
            foreach (var period in periodAllotments)
            {
                if (period < 1 || period > 20)
                    throw new ArgumentException($"Period allotment must be between 1 and 20. Invalid value: {period}");
            }

            var courses = subjectNames.Select((name, index) => new CurriculumCourse
            {
                CreatedBy = "admin",
                SubjectName = name,
                GradeLevel = gradeLevel,
                PeriodAllotmentPerWeek = periodAllotments[index],
                CreatedDate = DateTime.UtcNow
            }).ToList();

            await _repository.AddRangeAsync(courses);
        }
    }
    }