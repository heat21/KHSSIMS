using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Application.Dtos.KSHSMSCourseRelated.DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Domain.Common;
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
    // ClassService.cs
    public class ClassService : IClassService
    {
        private readonly IClassRepository _repo;
        private readonly IMapper _mapper;

        public ClassService(IClassRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<ClassDto>> GetAllAsync()
        {
            var classes = await _repo.GetAllAsync();
            return _mapper.Map<List<ClassDto>>(classes);
        }

        public async Task<ClassDto> GetByIdAsync(int id)
        {
            var classEntity = await _repo.GetByIdAsync(id);
            return _mapper.Map<ClassDto>(classEntity);
        }

        public async Task<ClassDto> CreateAsync(ClassDto dto)
        {
            if (await _repo.ExistsAsync(dto.Name, dto.GradeLevel))
                throw new InvalidOperationException("Class already exists");

            var entity = _mapper.Map<Class>(dto);
            await _repo.AddAsync(entity);
            return _mapper.Map<ClassDto>(entity);
        }

        public async Task<ClassDto> UpdateAsync(int id, ClassDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException("Class not found");

            _mapper.Map(dto, entity);
            await _repo.UpdateAsync(entity);
            return _mapper.Map<ClassDto>(entity);
        }

        public async Task<ApiResponse> DeleteAsync(int id)
        {
            var success = await _repo.DeleteAsync(id);
            return new ApiResponse
            {
                Succeeded = success,
                Message = success ? "Class deleted successfully" : "Failed to delete class"
            };
        }

        public async Task<List<ClassDto>> GetByGradeLevelAsync(GradeLevel gradeLevel)
        {
            var classes = await _repo.GetByGradeLevelAsync(gradeLevel);
            return _mapper.Map<List<ClassDto>>(classes);
        }
    }
}
