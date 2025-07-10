using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAV.Domain.Repositories;
using DAV.Application.Common;
using DAV.Domain.Models;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Domain.Models.SIMS.StudentBio;

// RegistrationService.cs
namespace DAV.Application.Services
{
    // RegistrationService.cs
    
        public class RegistrationService : IRegistrationService
        {
            private readonly IStudentCourseRegistrationRepository _registrationRepo;
            private readonly ISemesterRepository _semesterRepo;
            private readonly ICurriculumCourseRepository _courseRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegistrationService(
                IStudentCourseRegistrationRepository registrationRepo,
                ISemesterRepository semesterRepo,
                ICurriculumCourseRepository courseRepo, IUnitOfWork unitOfWork, IMapper mapper)
            {
                _registrationRepo = registrationRepo;
                _semesterRepo = semesterRepo;
                _courseRepo = courseRepo;

            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<RegistrationResult> RegisterStudentAsync(StudentRegistrationRequestDto model)
            {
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
                    if (await _registrationRepo.IsRegisteredAsync(model.StudentBioId, courseId, model.SemesterId))
                        continue;

                    registrations.Add(new StudentCourseRegistration
                    {
                        CreatedBy = "admin",
                        StudentBioId = model.StudentBioId,
                        CurriculumCourseId = courseId,
                        SemesterId = model.SemesterId,
                        Status = "Registered"
                    });
                }

                if (!registrations.Any())
                    return new RegistrationResult(false, "No new courses selected");

                await _registrationRepo.RegisterBulkAsync(registrations);
                return new RegistrationResult(true, $"Registered {registrations.Count} courses", registrations.Count);
            }

            public async Task<RegistrationViewModel> GetRegistrationDataAsync()
            {
                var semesters = await _registrationRepo.GetActiveSemestersAsync();
                return new RegistrationViewModel
                {
                    AvailableSemesters = semesters.Select(s => new Semester
                    { CreatedBy ="admin",
                        Id = s.Id,
                        Name = s.Name
                        // Map other properties as needed
                    }).ToList()
                };
            }

            public async Task<List<CurriculumCourseDto>> GetCoursesByGradeLevelAsync(int gradeLevel)
            {
                var courses = await _courseRepo.GetByGradeLevelAsync(gradeLevel);
                return courses.Select(c => new CurriculumCourseDto
                {
                    Id = c.Id,
                    SubjectName = c.SubjectName,
                    GradeLevel = c.GradeLevel,
                    Status = c.Status ?? "Active"
                }).ToList();
            }
        public async Task<List<StudentBioDto>> GetStudentsForAssessmentAsync(int assessmentId)
        {
            var students = await _registrationRepo.GetStudentsByAssessmentIdAsync(assessmentId);
            return _mapper.Map<List<StudentBioDto>>(students);
        }
    }
    }




