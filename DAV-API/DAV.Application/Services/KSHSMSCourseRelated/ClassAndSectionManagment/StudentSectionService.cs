using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Services
{
    public class StudentSectionService : IStudentSectionService
    {
        private readonly IStudentSectionRepository _repo;
        private readonly IStudentBioRepository _studentRepo;
        private readonly ISectionRepository _sectionRepo;
        private readonly IMapper _mapper;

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

            //if (student.GradeLevel != section.Class.GradeLevel)
            //{
            //    throw new InvalidOperationException("Grade level mismatch");
            //}

            var entity = _mapper.Map<StudentSection>(dto);
            entity.EnrollmentDate = DateTime.UtcNow;
            entity.Status = "Active";
            await _repo.AddAsync(entity);
            return _mapper.Map<StudentSectionDto>(entity);
        }
        public async Task<PagedResponse<StudentSectionDto>> GetAllAsync(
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

                var dtos = _mapper.Map<List<StudentSectionDto>>(items);

                return new PagedResponse<StudentSectionDto>
                {
                    Items = dtos,
                    TotalCount = totalCount,
                    PageNumber = page,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                return new PagedResponse<StudentSectionDto>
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
                var section = await _repo.GetByIdAsync(newSectionId);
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
                   // Message = $"Successfully transferred {entities.Count} students"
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