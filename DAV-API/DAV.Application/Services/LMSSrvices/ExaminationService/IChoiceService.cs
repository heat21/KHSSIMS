using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public interface IChoiceService
    {
        Task<ResultMessageDto> Create(ChoiceDto dto);
        Task<ApiItemResponse<ChoiceDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ChoiceDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ChoiceDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ChoiceDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
