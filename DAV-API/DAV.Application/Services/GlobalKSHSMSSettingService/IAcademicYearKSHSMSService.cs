using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Domain.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Services.GlobalKSHSMSSettingService
{
    public interface IAcademicYearKSHSMSService
    {
        Task<List<FiscalYearDto>> GetAllFiscalYearsAsync();
        //Task<Guid> CreateFiscalYearAsync(FiscalYearDto dto); // Changed to Guid
        Task UpdateFiscalYearStatusAsync();

        Task<ResultMessageDto> Create(FiscalYearDto dto);
        Task<ResultMessageDto> Edit(FiscalYearDto dto);
        Task<ApiItemResponse<FiscalYearDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<FiscalYearDto>> GetById(int id); // Changed to Guid
        Task<IReadOnlyList<FiscalYearDto>> GetList();
        Task<ResultMessageDto> Delete(int id); // Changed to Guid
    }
}