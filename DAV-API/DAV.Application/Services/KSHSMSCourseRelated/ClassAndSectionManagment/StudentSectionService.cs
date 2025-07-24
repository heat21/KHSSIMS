using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;

using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Application.Services
{
    public class StudentSectionService : IStudentSectionService
    {
        private readonly IStudentSectionRepository _repo;
        private readonly IStudentBioRepository _studentRepo;
        private readonly ISectionRepository _sectionRepo;
        private readonly IMapper _mapper;
        private readonly Random _random = new Random(); // Created internally

        public StudentSectionService(
            IStudentSectionRepository repo,
            IStudentBioRepository studentRepo,
            ISectionRepository sectionRepo,
            IMapper mapper)
        {
            _repo = repo;
            _studentRepo = studentRepo;
            _sectionRepo = sectionRepo;
            _mapper = mapper;
        }


//public async Task<AssignmentDataDto> GetAssignmentDataAsync(int gradeLevel)
//{
//    try
//    {
//        // 1. Get all students for grade level (not just unassigned)
//                var allStudents = await _studentRepo.GetUnassignedByGradeLevelAsync(gradeLevel);
//                var allSections = await _sectionRepo.GetAvailableByGradeLevelAsync(gradeLevel);
//                // 2. Get all sections for grade level (not just available)
        
//        // 3. Get all existing assignments for these students and sections
//        var studentIds = allStudents.Select(s => s.StudentBioId).ToList();
//        var sectionIds = allSections.Select(s => s.Id).ToList();
//        var existingAssignments = await _repo.GetExistingAssignmentsAsync(studentIds, sectionIds);
//                var availableSections = allSections.Select(section =>
//                {
//                    var assignedCount = existingAssignments.Count(a => a.SectionId == section.Id);
//                    return new SectionDto
//                    {
//                        Id = section.Id,
//                        Name = section.Name,
//                        ClassId = section.ClassId,
//                        ClassName = section.Class?.Name ?? "N/A",
//                        Capacity = section.Capacity,
//                        CurrentEnrollment = section.Capacity - assignedCount, // Remaining spaces
//                        CurrentStudents = assignedCount // Current student count
//                    };
//                }).ToList();

//                // 4. Filter to get truly unassigned students
//                // In your service layer
//                var unassignedStudents = allStudents
//                    .Where(student => !existingAssignments.Any(a => a.StudentBioId == student.StudentBioId))
//                    .Select(student => new StudentBioDto
//                    { PhoneNumber =student.PhoneNumber,
//                    MiddleName =student.LastName,
//                    LastName= student.LastName,
//                    FirstName =student.FirstName,
//                    BirthDate =student.BirthDate,
//                        StudentBioId = student.StudentBioId,
//                        FullName = $"{student.FirstName} {student.MiddleName} {student.LastName}",
//                        Gender = (Gender)Enum.Parse(typeof(Gender), student.Gender.ToString()),
//                        CurrentSectionId = existingAssignments
//                            .FirstOrDefault(a => a.StudentBioId == student.StudentBioId)?.SectionId
//                    })
//                    .ToList();

//                // 5. Filter to get truly available sections (with capacity)
//                var availableSections = allSections
//            .Where(section => 
//                section.StudentSections.Count < section.Capacity &&
//                existingAssignments.Count(a => a.SectionId == section.Id) < section.Capacity)
//            .ToList();
        
//        return new AssignmentDataDto
//        {
//            UnassignedStudents = _mapper.Map<List<StudentBioDto>>(unassignedStudents),
//            AvailableSections = _mapper.Map<List<SectionDto>>(availableSections)
//        };
//    }
//    catch (Exception ex)
//    {
//        // Log error
//        throw; // Or return a default/error DTO
//    }
//}
        public async Task<AssignmentDataDto> GetAssignmentDataAsync(int gradeLevel)
        {
            try
            {
                var allStudents = await _studentRepo.GetUnassignedByGradeLevelAsync(gradeLevel);
                var allSections = await _sectionRepo.GetAvailableByGradeLevelAsync(gradeLevel);
                var studentIds = allStudents.Select(s => s.StudentBioId).ToList();
                var sectionIds = allSections.Select(s => s.Id).ToList();
                var existingAssignments = await _repo.GetExistingAssignmentsAsync(studentIds, sectionIds);

                // Calculate remaining capacity for each section
                var availableSections = allSections.Select(section =>
                {
                    var assignedCount = existingAssignments.Count(a => a.SectionId == section.Id);
                    return new SectionGetDto
                    {
                        Id = section.Id,
                        Name = section.Name,
                        ClassId = section.ClassId,
                        ClassName = section.Class?.Name ?? "N/A",
                        Capacity = section.Capacity,
                        CurrentEnrollment = section.Capacity - assignedCount, // Remaining spaces
                        CurrentStudents = assignedCount // Current student count
                    };
                }).ToList();

                var unassignedStudents = allStudents
                    .Where(student => !existingAssignments.Any(a => a.StudentBioId == student.StudentBioId))
                    .Select(student => new StudentBioDto
                    {
                        PhoneNumber = student.PhoneNumber,
                        MiddleName = student.LastName,
                        LastName = student.LastName,
                        FirstName = student.FirstName,
                        BirthDate = student.BirthDate,
                        StudentBioId = student.StudentBioId,
                       // FullName = $"{student.FirstName} {student.MiddleName} {student.LastName}",
                        Gender = (Gender)Enum.Parse(typeof(Gender), student.Gender.ToString()),
                        CurrentSectionId = existingAssignments
                            .FirstOrDefault(a => a.StudentBioId == student.StudentBioId)?.SectionId
                    })
                    .ToList();


                return new AssignmentDataDto
                {
                    UnassignedStudents = unassignedStudents,
                    AvailableSections = availableSections
                };
            }
            catch (Exception ex)
            {
                // Log error
                throw;
            }
        }

        public async Task<ApiResponse> ManualAssignStudentsAsync(List<StudentSectionDto> assignments)
        {
            // 1. Validate capacity
            var validationResult = await ValidateCapacity(assignments);
            if (!validationResult.Succeeded)
            {
                return validationResult;
            }

            // 2. Map to entities and save
            var entities = _mapper.Map<List<StudentSection>>(assignments);
            await _repo.AddRangeAsync(entities);

            return new ApiResponse
            {
                Succeeded = true,
                Message = "Students assigned successfully"
            };
        }

        private async Task<ApiResponse> ValidateCapacity(List<StudentSectionDto> assignments)
        {
            var sectionIds = assignments.Select(a => a.SectionId).Distinct().ToList();
            var sections = await _sectionRepo.GetSectionsByIds(sectionIds);

            var capacityIssues = new List<string>();

            foreach (var group in assignments.GroupBy(a => a.SectionId))
            {
                var section = sections.First(s => s.Id == group.Key);
                var currentCount = await _repo.GetStudentCountForSectionAsync(group.Key);
                var newAssignments = group.Count();

                if (currentCount + newAssignments > section.Capacity)
                {
                    capacityIssues.Add(
                        $"Section {section.Name} will exceed capacity ({currentCount + newAssignments}/{section.Capacity})");
                }
            }

            if (capacityIssues.Any())
            {
                return new ApiResponse
                {
                    Succeeded = false,
                    Message = string.Join(", ", capacityIssues)
                };
            }

            return new ApiResponse { Succeeded = true };
        }

        public async Task<List<StudentSectionExportDto>> GetAllForExportAsync()
        {
            var items = await _repo.GetAllForExportAsync();
            return _mapper.Map<List<StudentSectionExportDto>>(items);
        }
        public async Task<List<StudentSectionDto>> GetByStudentAsync(int studentBioId)
        {
            var studentSections = await _repo.GetByStudentAsync(studentBioId);
            return _mapper.Map<List<StudentSectionDto>>(studentSections);
        }

        public async Task<List<StudentSectionDto>> GetBySectionAsync(int sectionId)
        {
            var studentSections = await _repo.GetBySectionAsync(sectionId);
            return _mapper.Map<List<StudentSectionDto>>(studentSections);
        }

        public async Task<StudentSectionDto> EnrollStudentAsync(StudentSectionDto dto)
        {
            var student = await _studentRepo.GetByIdAsync(dto.StudentBioId);
            if (student == null)
                throw new KeyNotFoundException("Student not found");

            var section = await _sectionRepo.GetByIdAsync(dto.SectionId);
            if (section == null)
                throw new KeyNotFoundException("Section not found");

            var entity = _mapper.Map<StudentSection>(dto);
            entity.EnrollmentDate = DateTime.UtcNow;
            entity.Status = "Active";
            await _repo.AddAsync(entity);
            return _mapper.Map<StudentSectionDto>(entity);
        }

        // In StudentSectionService.cs

        public async Task<PagedResponse<StudentSectionListDto>> GetAllAsync(
       string status = null,
       int? studentBioId = null,
       DateTime? dateFrom = null,
       DateTime? dateTo = null,
       string sortColumn = "Id",
       string sortDirection = "asc",
       int page = 1,
       int pageSize = 10)
        {
            try
            {
                var items = await _repo.GetFilteredAsync(
                    status, studentBioId, dateFrom, dateTo,
                    sortColumn, sortDirection, page, pageSize);

                var totalCount = await _repo.GetFilteredCountAsync(
                    status, studentBioId, dateFrom, dateTo);

                var dtos = items.Select(ss => new StudentSectionListDto
                {
                    Id = ss.Id,
                    StudentBioId = ss.StudentBioId,
                    SectionId = ss.SectionId,
                    EnrollmentDate = ss.EnrollmentDate,
                    ExitDate = ss.ExitDate,
                    Status = ss.Status,
                    Student = new StudentBioDto
                    {
                        StudentBioId = ss.StudentBio.StudentBioId,
                        MiddleName = ss.StudentBio.LastName,
                        LastName = ss.StudentBio.LastName,
                        FirstName = ss.StudentBio.FirstName,

                        //FullName = $"{ss.StudentBio.FirstName} {ss.StudentBio.MiddleName} {ss.StudentBio.LastName}",
                        Gender = ss.StudentBio.Gender
                    },
                    Section = new SectionGetDto
                    {
                        Id = ss.Section.Id,
                        Name = ss.Section.Name,
                        Class = new ClassDto
                        {
                            GradeLevel = ss.Section.Class.GradeLevel
                        }
                    }
                }).ToList();

                return new PagedResponse<StudentSectionListDto>
                {
                    Items = dtos,
                    TotalCount = totalCount,
                    PageNumber = page,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                return new PagedResponse<StudentSectionListDto>
                {
                    Succeeded = false,
                    Message = ex.Message
                };
            }
        }
        public async Task<ApiResponse> DistributeStudentsRandomlyAsync(int gradeLevel)
        {
            try
            {
                // 1. Get unassigned students
                var unassignedStudents = await _studentRepo.GetUnassignedByGradeLevelAsync(gradeLevel);
                if (!unassignedStudents.Any())
                    return new ApiResponse { Succeeded = false, Message = "No unassigned students found" };

                // 2. Get available sections with capacity
                var availableSections = await _sectionRepo.GetAvailableByGradeLevelAsync(gradeLevel);
                if (!availableSections.Any())
                    return new ApiResponse { Succeeded = false, Message = "No available sections with capacity" };

                // 3. Random distribution logic using internal Random instance
                var shuffledStudents = unassignedStudents.OrderBy(x => _random.Next()).ToList();
                var sectionQueue = new Queue<Section>(availableSections
                    .OrderBy(s => s.StudentSections.Count / (double)s.Capacity));

                var assignments = new List<StudentSection>();
                foreach (var student in shuffledStudents)
                {
                    // Round-robin assignment
                    var section = sectionQueue.Dequeue();
                    sectionQueue.Enqueue(section);

                    if (section.StudentSections.Count >= section.Capacity)
                        continue;

                    assignments.Add(new StudentSection
                    {
                        CreatedBy = "admin",
                        StudentBioId = student.StudentBioId,
                        SectionId = section.Id,
                        EnrollmentDate = DateTime.UtcNow,
                        Status = "Active"
                    });
                }

                // 4. Check for existing assignments
                var existingAssignments = await _repo.GetExistingAssignmentsAsync(
                    assignments.Select(a => a.StudentBioId).ToList(),
                    assignments.Select(a => a.SectionId).ToList());

                assignments = assignments.Where(a => !existingAssignments.Any(e =>
                    e.StudentBioId == a.StudentBioId &&
                    e.SectionId == a.SectionId))
                    .ToList();

                if (assignments.Any())
                {
                    await _repo.BulkAddAsync(assignments);
                    return new ApiResponse
                    {
                        Succeeded = true,
                        Message = $"Assigned {assignments.Count} students to sections"
                    };
                }

                return new ApiResponse
                {
                    Succeeded = false,
                    Message = "No new assignments were made (students may already be assigned)"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ApiResponse> BulkGraduateAsync(List<int> ids)
        {
            try
            {
                var entities = await _repo.GetByIdsAsync(ids);
                foreach (var entity in entities)
                {
                    entity.Status = "Graduated";
                }

                await _repo.UpdateRangeAsync(entities);
                return new ApiResponse
                {
                    Succeeded = true,
                    Message = $"Successfully graduated {entities.Count} students"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ApiResponse> BulkTransferAsync(List<int> studentSectionIds, int newSectionId)
        {
            try
            {
                var section = await _sectionRepo.GetByIdAsync(newSectionId);
                if (section == null)
                {
                    return new ApiResponse
                    {
                        Succeeded = false,
                        Message = "Section not found"
                    };
                }

                var entities = await _repo.GetByIdsAsync(studentSectionIds);
                foreach (var entity in entities)
                {
                    entity.SectionId = newSectionId;
                }

                await _repo.UpdateRangeAsync(entities);
                return new ApiResponse
                {
                    Succeeded = true,
                    Message = $"Successfully transferred {entities.Count} students"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ApiResponse> DeleteAsync(int id)
        {
            try
            {
                await _repo.DeleteAsync(id);
                return new ApiResponse
                {
                    Succeeded = true,
                    Message = "Student section deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Succeeded = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<StudentSectionDto> TransferStudentAsync(int id, StudentSectionDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException("Enrollment not found");

            _mapper.Map(dto, entity);
            await _repo.UpdateAsync(entity);
            return _mapper.Map<StudentSectionDto>(entity);
        }

        public async Task<ApiResponse> GraduateStudentAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null)
                return new ApiResponse { Succeeded = false, Message = "Enrollment not found" };

            entity.Status = "Graduated";
            var success = await _repo.UpdateAsync(entity);
            return new ApiResponse
            {
                Succeeded = success,
                Message = success ? "Student graduated successfully" : "Failed to graduate student"
            };
        }
    }
}