using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.KSHSMSCourseRelated.DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Application.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IStudentCourseRegistrationRepository _registrationRepo;
        private readonly ISemesterRepository _semesterRepo;
        private readonly ICurriculumCourseRepository _courseRepo;
        private readonly IStudentBioRepository _studentRepo;
        private readonly IMapper _mapper;
        private readonly IStudentSectionRepository _sectionRepo;

        public RegistrationService(
            IStudentCourseRegistrationRepository registrationRepo,
            ISemesterRepository semesterRepo,
            ICurriculumCourseRepository courseRepo,
            IStudentBioRepository studentRepo,
            IMapper mapper,
            IStudentSectionRepository sectionRepo)
        {
            _registrationRepo = registrationRepo;
            _semesterRepo = semesterRepo;
            _courseRepo = courseRepo;
            _studentRepo = studentRepo;
            _mapper = mapper;
            _sectionRepo = sectionRepo;
        }

        public async Task<RegistrationResult> RegisterStudentAsync(StudentRegistrationRequestDto model)
        {
            var studentSection = await _sectionRepo.GetByStudentAsync(model.StudentBioId);
            if (studentSection == null)
                return new RegistrationResult(false, "Student has not selected any section yet");
            foreach (var sec in studentSection)
                {
                model.StudentSectionId = sec.Id;
            };
        
            // Verify student is enrolled in this section
            //var isEnrolled = await _sectionRepo.IsStudentEnrolledAsync(model.StudentBioId, studentSection.FirstOrDefault();
            //if (!isEnrolled)
            //    return new RegistrationResult(false, "Student is not enrolled in the selected section");

            if (model.SelectedCourseIds == null || model.SelectedCourseIds.Count == 0)
            {
                return new RegistrationResult(false, "No courses selected");
            }

            var semester = await _semesterRepo.GetByIdAsync(model.SemesterId);
            if (semester == null ||
                DateTime.Today < semester.RegistrationOpen ||
                DateTime.Today > semester.RegistrationClose)
            {
                return new RegistrationResult(false, "Registration period is closed");
            }

            var registrations = new List<StudentCourseRegistration>();
            foreach (var courseId in model.SelectedCourseIds)
            {
                if (await _registrationRepo.IsRegisteredAsync(model.StudentSectionId, model.StudentBioId, courseId, model.SemesterId))
                    continue;

                registrations.Add(new StudentCourseRegistration
                {
                    CreatedBy = "admin",
                    StudentBioId = model.StudentBioId,
                    CurriculumCourseId = courseId,
                    SemesterId = model.SemesterId,
                    StudentSectionId = model.StudentSectionId,
                    Status = "Registered"
                });
            }

            if (!registrations.Any())
                return new RegistrationResult(false, "No new courses selected");

            await _registrationRepo.RegisterBulkAsync(registrations);
            return new RegistrationResult(true, $"Registered {registrations.Count} courses", registrations.Count);
        }
        public async Task<List<RegistrationListItemDto>> GetAllRegistrationsAsync()
        {
            var registrations = await _registrationRepo.GetAllAsync();
            var result = new List<RegistrationListItemDto>();

            foreach (var group in registrations.GroupBy(r => new { r.StudentSectionId, r.StudentBioId, r.SemesterId }))
            {
                var student = await _studentRepo.GetByIdAsync(group.Key.StudentBioId);
                var semester = await _semesterRepo.GetByIdAsync(group.Key.SemesterId);
                var section = await _sectionRepo.GetByIdAsync(group.Key.StudentSectionId);
                // Get the most recent registration date from the group
                var mostRecentRegistration = group.OrderByDescending(r => r.CreatedDate).First();

                result.Add(new RegistrationListItemDto
                {
                    Id = mostRecentRegistration.Id,
                    StudentRegistrationId = group.Key.StudentBioId,
                    StudentFullName = $"{student?.FirstName} {student?.LastName}".Trim() ?? "Unknown",
                    GradeLevel = (Domain.Common.GradeLevel)(student?.GradeLevel ?? 0),
                    SemesterId = group.Key.SemesterId,
                    SemesterName = semester?.Name ?? "Unknown",
                    CourseCount = group.Count(),
                    StudentSectionId =group.Key.StudentSectionId,
                    CreatedDate = mostRecentRegistration.CreatedDate, // This is the key line
                    CourseIds = group.Select(r => r.CurriculumCourseId).ToList()
                });
            }

            return result.OrderByDescending(r => r.CreatedDate).ToList();
        }
        public async Task<RegistrationDetailsDto> GetRegistrationDetailsAsync(int id)
        {
            var registration = await _registrationRepo.GetByIdAsync(id);
            if (registration == null) return null;

            var student = await _studentRepo.GetByIdAsync(registration.StudentBioId);
            var semester = await _semesterRepo.GetByIdAsync(registration.SemesterId);
            var course = await _courseRepo.GetByIdAsync(registration.CurriculumCourseId);

            // Get all registrations for this student in this semester
            var allRegistrations = await _registrationRepo.GetByStudentAndSemesterAsync(
                registration.StudentBioId,
                registration.SemesterId);

            var courses = new List<CurriculumCourseDto>();
            foreach (var reg in allRegistrations)
            {
                var c = await _courseRepo.GetByIdAsync(reg.CurriculumCourseId);
                if (c != null)
                {
                    courses.Add(_mapper.Map<CurriculumCourseDto>(c));
                }
            }

            return new RegistrationDetailsDto
            {
                Id = registration.Id,
                StudentRegistrationId = registration.StudentBioId,
                StudentFullName = student?.FirstName ?? "Unknown",
                GradeLevel = (Domain.Common.GradeLevel)student.GradeLevel,
                SemesterId = registration.SemesterId,
                SemesterName = semester?.Name ?? "Unknown",
                SemesterStartDate = semester?.StartDate ?? DateTime.MinValue,
                SemesterEndDate = semester?.EndDate ?? DateTime.MinValue,
                RegistrationDate = registration?.RegistrationDate ?? DateTime.MinValue,

                Courses = courses
            };
        }

        public async Task<bool> DeleteRegistrationAsync(int id)
        {
            return await _registrationRepo.DeleteAsync(id);
        }
        public async Task<RegistrationResult> UpdateRegistrationAsync(StudentRegistrationRequestDto model)
        {
            if (model.SelectedCourseIds == null || model.SelectedCourseIds.Count == 0)
            {
                return new RegistrationResult(false, "No courses selected");
            }

            // Get existing registrations
            var existingRegistrations = await _registrationRepo.GetByStudentAndSemesterAsync(
                model.StudentBioId, // Changed from StudentBioId to match DTO
                model.SemesterId);

            // Determine courses to add and remove
            var existingCourseIds = existingRegistrations.Select(r => r.CurriculumCourseId).ToList();
            var coursesToAdd = model.SelectedCourseIds.Except(existingCourseIds).ToList();
            var coursesToRemove = existingCourseIds.Except(model.SelectedCourseIds).ToList();

            // Add new courses
            var addedCount = 0;
            foreach (var courseId in coursesToAdd)
            {
                var registration = new StudentCourseRegistration
                {
                    StudentBioId = model.StudentBioId, // Changed from StudentBioId to match DTO
                    CurriculumCourseId = courseId,
                    SemesterId = model.SemesterId,
                    Status = "Registered",
                    CreatedBy = "System"
                };

                try
                {
                    await _registrationRepo.AddAsync(registration);
                    addedCount++;
                }
                catch
                {
                    // Log error if needed
                }
            }

            // Remove unselected courses
            var removedCount = 0;
            foreach (var courseId in coursesToRemove)
            {
                var registration = existingRegistrations.FirstOrDefault(r => r.CurriculumCourseId == courseId);
                if (registration != null)
                {
                    var success = await _registrationRepo.DeleteAsync(registration.Id);
                    if (success) removedCount++;
                }
            }

            return new RegistrationResult(
                true,
                $"Updated registration: Added {addedCount} courses, removed {removedCount} courses",
                addedCount);
        }
        public async Task<StudentCourseRegistrationDto> GetRegisteredCoursesWithDetailsAsync(int studentBioId, int semesterId)
        {
            return await _registrationRepo.GetRegisteredCoursesWithDetailsAsync(studentBioId, semesterId);
        }
        public async Task<List<SemesterDto>> GetAvailableSemestersAsync()
        {
            var semesters = await _semesterRepo.GetActiveSemestersAsync();
            return _mapper.Map<List<SemesterDto>>(semesters);
        }
       
        public async Task<List<CurriculumCourseDto>> GetCoursesByGradeLevelAsync(int gradeLevel)
        {
            var courses = await _courseRepo.GetByGradeLevelAsync(gradeLevel);
            return _mapper.Map<List<CurriculumCourseDto>>(courses);
        }
        //public async Task<IReadOnlyList<CurriculumCourseDto>> GetList()
        //{
        //    var countries = await _CounrseRepository.GetAsync();
        //    var list = _mapper.Map<List<CurriculumCourseDto>>(countries);
        //    return list;
        //}
    }
}