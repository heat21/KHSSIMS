using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.KSHSMSCourseRelated;
using DAV.Domain.Models;
using DAV.Domain.Repositories;

namespace DAV.Application.Services
{
    namespace DAV.Application.Services
    {
        public class SectionService : ISectionService
        {
            private readonly ISectionRepository _repo;
            private readonly IClassRepository _classRepo;
            private readonly IMapper _mapper;

            public SectionService(ISectionRepository repo, IClassRepository classRepo, IMapper mapper)
            {
                _repo = repo;
                _classRepo = classRepo;
                _mapper = mapper;
            }

            public async Task<List<SectionMinimalDto>> GetAllMinimalAsync()
            {
                var sections = await _repo.GetAllMinimalAsync();
                return _mapper.Map<List<SectionMinimalDto>>(sections);
            }
            public async Task<List<SectionDto>> GetAllAsync()
            {
                var sections = await _repo.GetAllAsync();
                return _mapper.Map<List<SectionDto>>(sections);
            }

            public async Task<SectionDto> GetByIdAsync(int id)
            {
                var section = await _repo.GetByIdAsync(id);
                return _mapper.Map<SectionDto>(section);
            }

            public async Task<List<SectionDto>> GetByClassAsync(int classId)
            {
                var sections = await _repo.GetByClassIdAsync(classId);
                return _mapper.Map<List<SectionDto>>(sections);
            }

            public async Task<List<SectionDto>> GetBySemesterAsync(int semesterId)
            {
                var sections = await _repo.GetBySemesterAsync(semesterId);
                return _mapper.Map<List<SectionDto>>(sections);
            }

            public async Task<List<SectionDto>> GetAvailableByGradeLevelAsync(int gradeLevel)
            {
                var sections = await _repo.GetAvailableByGradeLevelAsync(gradeLevel);
                return _mapper.Map<List<SectionDto>>(sections);
            }
            public async Task<CreateSectionDto> CreateAsync(CreateSectionDto dto)
            {
                var @class = await _classRepo.GetByIdAsync(dto.ClassId);
                if (@class == null)
                    throw new KeyNotFoundException("Class not found");

                var entity = _mapper.Map<Section>(dto);
                entity.Code = $"{@class.Name.Substring(0, 3)}-{dto.Name}";
                await _repo.AddAsync(entity);
                return _mapper.Map<CreateSectionDto>(entity);
            }

            public async Task<SectionDto> UpdateAsync(int id, SectionDto dto)
            {
                var entity = await _repo.GetByIdAsync(id);
                if (entity == null)
                    throw new KeyNotFoundException("Section not found");

                _mapper.Map(dto, entity);
                await _repo.UpdateAsync(entity);
                return _mapper.Map<SectionDto>(entity);
            }

            public async Task<ApiResponse> DeleteAsync(int id)
            {
                var success = await _repo.DeleteAsync(id);
                return new ApiResponse
                {
                    Succeeded = success,
                    Message = success ? "Section deleted successfully" : "Failed to delete section"
                };
            }
        }
    }
}
