using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.GMS;
using DAV.Domain.Repositories.GMS;
using DAV.Domain.Common.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
using DAV.Application.Common;
using DAV.Domain.Models;

namespace DAV.Application.Services.GlobalKSHSMSSettingService
{
    public class AcademicYearKSHSMSService : IAcademicYearKSHSMSService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAcademicYearRepository _academicYearRepository;

        public AcademicYearKSHSMSService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IAcademicYearRepository academicYearRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _academicYearRepository = academicYearRepository;
        }

        public async Task<ResultMessageDto> Create(FiscalYearDto dto)
        {
            var fiscalYear = _mapper.Map<FiscalYear>(dto);
            fiscalYear.UpdateStatus();
            await _academicYearRepository.CreateAsync(fiscalYear);
            //await _unitOfWork.CommitAsync();
            return new ResultMessageDto
            {
                Message = "Fiscal year created successfully",
                Id = fiscalYear.Id // GUID
            };
        }

        public async Task<ResultMessageDto> Edit(FiscalYearDto dto)
        {
            var fiscalYear = await _academicYearRepository.Queryable()
                .Include(fy => fy.Semesters)
                .FirstOrDefaultAsync(fy => fy.Id == dto.Id); // GUID comparison

            if (fiscalYear == null)
                throw new KeyNotFoundException("Fiscal year not found");

            _mapper.Map(dto, fiscalYear);
            fiscalYear.UpdateStatus();
            await _academicYearRepository.UpdateAsync(fiscalYear);
            //await _unitOfWork.CommitAsync();
            return new ResultMessageDto
            {
                Message = "Fiscal year updated successfully",
                Id = fiscalYear.Id // GUID
            };
        }

        public async Task<ApiItemResponse<FiscalYearDto>> GetAll(Pageable pageable)
        {
            var query = _academicYearRepository.Queryable()
                .Include(fy => fy.Semesters)
                .ThenInclude(s => s.Periods);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pageable.PageNumber - 1) * pageable.PageSize)
                .Take(pageable.PageSize)
                .ToListAsync();

            return new ApiItemResponse<FiscalYearDto>
            {
                Data = _mapper.Map<List<FiscalYearDto>>(items),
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

        public async Task<ApiDetailResponse<FiscalYearDto>> GetById(int id) // GUID parameter
        {
            var fiscalYear = await _academicYearRepository.Queryable()
                .Include(fy => fy.Semesters)
                .ThenInclude(s => s.Periods)
                .FirstOrDefaultAsync(fy => fy.Id == id); // GUID comparison

            if (fiscalYear == null)
                throw new KeyNotFoundException("Fiscal year not found");

            return new ApiDetailResponse<FiscalYearDto>
            {
                Data = _mapper.Map<FiscalYearDto>(fiscalYear)
            };
        }

        public async Task<IReadOnlyList<FiscalYearDto>> GetList()
        {
            var list = await _academicYearRepository.Queryable()
                .Include(fy => fy.Semesters)
                .ToListAsync();

            return _mapper.Map<List<FiscalYearDto>>(list);
        }

        public async Task<ResultMessageDto> Delete(int id) // GUID parameter
        {
            var fiscalYear = await _academicYearRepository.GetByIdAsync(id);
            if (fiscalYear != null)
            {
                await _academicYearRepository.DeleteAsync(fiscalYear);
                //await _unitOfWork.CommitAsync();
            }
            return new ResultMessageDto
            {
                Message = "Fiscal year deleted successfully",
                Id = id // GUID
            };
        }

        public async Task UpdateFiscalYearStatusAsync()
        {
            var fiscalYears = await _academicYearRepository.Queryable().ToListAsync();
            foreach (var fy in fiscalYears)
            {
                fy.UpdateStatus();
                await _academicYearRepository.UpdateAsync(fy);
            }
            //await _unitOfWork.CommitAsync();
        }

        public async Task<List<FiscalYearDto>> GetAllFiscalYearsAsync()
        {
            return await _academicYearRepository.Queryable()
                .Include(fy => fy.Semesters)
                .ThenInclude(s => s.Periods)
                .Select(fy => new FiscalYearDto
                {
                    Id = fy.Id, // GUID
                    Name = fy.Name,
                    StartDate = fy.StartDate,
                    EndDate = fy.EndDate,
                    Status = fy.Status,
                    Semesters = fy.Semesters.Select(s => new SemesterDto
                    {
                        Id = s.Id, // GUID
                        Name = s.Name,
                        StartDate = s.StartDate,
                        EndDate = s.EndDate,
                        RegistrationOpen = s.RegistrationOpen,
                        RegistrationClose = s.RegistrationClose,
                        WithdrawalDeadline = s.WithdrawalDeadline,
                        ReadmissionDeadline = s.ReadmissionDeadline
                    }).ToList()
                })
                .ToListAsync();
        }

        //public async Task<int> CreateFiscalYearAsync(FiscalYearDto dto) // Changed to Guid
        //{
        //    var fiscalYear = _mapper.Map<FiscalYear>(dto);
        //    fiscalYear.UpdateStatus();
        //    await _academicYearRepository.CreateAsync(fiscalYear);
        //    await _unitOfWork.CommitAsync();
        //    return fiscalYear.Id; // GUID
        //}
    }
}