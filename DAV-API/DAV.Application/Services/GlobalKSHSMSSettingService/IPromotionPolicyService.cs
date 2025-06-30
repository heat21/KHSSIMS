using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;
using DAV.Domain.Common.Pagination;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Services.GlobalKSHSMSSettingService
{
    public interface IPromotionPolicyService
    {
        Task<List<PromotionPolicyDto>> GetAllPromotionPolicysAsync();
        //Task<Guid> CreatePromotionPolicyAsync(PromotionPolicyDto dto); // Changed to Guid
        Task UpdatePromotionPolicyStatusAsync();

        Task<ResultMessageDto> Create(PromotionPolicyDto dto);
        Task<ResultMessageDto> Edit(PromotionPolicyDto dto);
        Task<ApiItemResponse<PromotionPolicyDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<PromotionPolicyDto>> GetById(int id); // Changed to Guid
        Task<IReadOnlyList<PromotionPolicyDto>> GetList();
        Task<ResultMessageDto> Delete(int id); // Changed to Guid
    }
}