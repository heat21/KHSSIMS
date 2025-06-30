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
    public interface IExamSettingCategoryService
    {
        Task<ResultMessageDto> Create(ExamSettingCategoryDto dto);
        Task<ApiItemResponse<ExamSettingCategoryDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExamSettingCategoryDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExamSettingCategoryDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamSettingCategoryDto>> GetList();
        Task<IReadOnlyList<ExamSettingCategoryDto>> GetListByLicenseTypeId(int id);
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
