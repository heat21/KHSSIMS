using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Models;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Application.Services.GlobalKSHSMSSettingService
{
    public class PromotionPolicyService : IPromotionPolicyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPromotionPolicyRepository _promotionPolicyRepository;
        private readonly ICurriculumCourseRepository _curriculumCourseRepository;
        public PromotionPolicyService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IPromotionPolicyRepository promotionPolicyRepository, ICurriculumCourseRepository curriculumCourseRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _promotionPolicyRepository = promotionPolicyRepository;
            _curriculumCourseRepository = curriculumCourseRepository;
        }


        public async Task<ResultMessageDto> Create(PromotionPolicyDto dto)
        {
            var policy = new PromotionPolicy
            { CreatedBy = "Admin",
                FromGrade = dto.FromGrade,
                ToGrade = dto.ToGrade,
                OverallPassMark = (decimal)dto.OverallPassMark,
                Status = dto.Status
            };

            foreach (var subjectDto in dto.SubjectPassMarks)
            {
                var course = await _curriculumCourseRepository.GetByIdAsync(subjectDto.CurriculumCourseId);

                if (course == null)
                    throw new ArgumentException($"Invalid curriculum course ID: {subjectDto.CurriculumCourseId}");

                policy.SubjectPassMarks.Add(new SubjectPassMark
                { CreatedBy ="Admin",
                    CurriculumCourseId = subjectDto.CurriculumCourseId,
                    PassMark = (decimal)subjectDto.PassMark,
                    SubjectName = course.SubjectName
                });
            }

            await _promotionPolicyRepository.CreateAsync(policy);
            //await _unitOfWork.CommitAsync();

            return new ResultMessageDto
            {
                Message = "Promotion policy created successfully",
                Id = policy.Id
            };
        }

        public async Task<ResultMessageDto> Edit(PromotionPolicyDto dto)
        {
            var policy = await _promotionPolicyRepository.Queryable()
                .Include(p => p.SubjectPassMarks)
                .FirstOrDefaultAsync(p => p.Id == dto.Id);

            if (policy == null)
                throw new KeyNotFoundException("Policy not found");

            // Update main properties
            policy.FromGrade = dto.FromGrade;
            policy.ToGrade = dto.ToGrade;
            policy.OverallPassMark = (decimal)dto.OverallPassMark;
            policy.Status = dto.Status;

            // Update subject pass marks
            var existingSubjects = policy.SubjectPassMarks.ToList();
            policy.SubjectPassMarks.Clear();

            foreach (var subjectDto in dto.SubjectPassMarks)
            {
                var course = await _curriculumCourseRepository.GetByIdAsync(subjectDto.CurriculumCourseId);

                if (course == null)
                    throw new ArgumentException($"Invalid curriculum course ID: {subjectDto.CurriculumCourseId}");

                var existingSubject = existingSubjects.FirstOrDefault(s => s.Id == subjectDto.Id);

                if (existingSubject != null)
                {
                    existingSubject.CurriculumCourseId = subjectDto.CurriculumCourseId;
                    existingSubject.PassMark = (decimal)subjectDto.PassMark;
                    existingSubject.SubjectName = course.SubjectName;
                    policy.SubjectPassMarks.Add(existingSubject);
                }
                else
                {
                    policy.SubjectPassMarks.Add(new SubjectPassMark
                    { CreatedBy = "Admin",
                        CurriculumCourseId = subjectDto.CurriculumCourseId,
                        PassMark = (decimal)subjectDto.PassMark,
                        SubjectName = course.SubjectName
                    });
                }
            }

            await _promotionPolicyRepository.UpdateAsync(policy);
            //await _unitOfWork.CommitAsync();

            return new ResultMessageDto
            {
                Message = "Policy updated successfully",
                Id = policy.Id
            };
        }

        public async Task<ApiItemResponse<PromotionPolicyDto>> GetAll(Pageable pageable)
        {
            var query = _promotionPolicyRepository.Queryable()
                .Include(p => p.SubjectPassMarks);

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(p => p.FromGrade)
                .Skip((pageable.PageNumber - 1) * pageable.PageSize)
                .Take(pageable.PageSize)
                .ToListAsync();

            return new ApiItemResponse<PromotionPolicyDto>
            {
                Data = _mapper.Map<List<PromotionPolicyDto>>(items),
                Meta = new Meta
                {
                    Pagination = new Pagination
                    {
                        PageNumber = pageable.PageNumber,
                        PageSize = pageable.PageSize,
                        TotalCount = totalCount,
                        TotalPages = (int)Math.Ceiling(totalCount / (double)pageable.PageSize)
                    }
                }
            };
        }
        public async Task<ApiDetailResponse<PromotionPolicyDto>> GetById(int id)
        {
            var policy = await _promotionPolicyRepository.Queryable()
                .Include(p => p.SubjectPassMarks)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (policy == null)
                throw new KeyNotFoundException("Promotion policy not found");

            return new ApiDetailResponse<PromotionPolicyDto>
            {
                Data = _mapper.Map<PromotionPolicyDto>(policy)
            };
        }

        public async Task<IReadOnlyList<PromotionPolicyDto>> GetList()
        {
            var list = await _promotionPolicyRepository.Queryable()
                .Include(p => p.SubjectPassMarks)
                .OrderBy(p => p.FromGrade)
                .ToListAsync();

            return _mapper.Map<List<PromotionPolicyDto>>(list);
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var policy = await _promotionPolicyRepository.GetByIdAsync(id);
            if (policy != null)
            {
                await _promotionPolicyRepository.DeleteAsync(policy);
               // await _unitOfWork.CommitAsync();
            }
            return new ResultMessageDto
            {
                Message = "Promotion policy deleted successfully",
                Id = id
            };
        }

        public async Task UpdatePromotionPolicyStatusAsync()
        {
            // Implement status update logic if needed
            await Task.CompletedTask;
        }

        public async Task<List<PromotionPolicyDto>> GetAllPromotionPolicysAsync()
        {
            var policies = await _promotionPolicyRepository.Queryable()
                .Include(p => p.SubjectPassMarks)
                .OrderBy(p => p.FromGrade)
                .ToListAsync();

            return _mapper.Map<List<PromotionPolicyDto>>(policies);
        }
    }
}