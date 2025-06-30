using AutoMapper;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Repositories.VMS;
using static DAV.Domain.Models.VMS.VehicleRegistration;



namespace DAV.Application.Services.VMSServices
{
    public class FileAttachmentService : IFileAttachmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IFileAttachmentRepository _FileAttachmentRepository;

        public FileAttachmentService(IUnitOfWork unitOfWork, IMapper mapper, IFileAttachmentRepository FileAttachmentRepository)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _FileAttachmentRepository = FileAttachmentRepository;
        }


        public async Task<ResultMessageDto> Create(FileAttachmentDto dto)
        {
            var f = _mapper.Map<FileAttachment>(dto);
            await _unitOfWork.FileAttachmentRepository.CreateAsync(f);

            return new ResultMessageDto() { Message = "Item is created successfully" };
        }

        public async Task<ResultMessageDto> Delete(int id)
        {
            var ls = await _unitOfWork.FileAttachmentRepository.GetByIdAsync(id);

            if (ls != null)
            {
                await _unitOfWork.FileAttachmentRepository.DeleteAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is deleted successfully ", Id = id };
        }

        public async Task<ResultMessageDto> Edit(FileAttachmentDto dto)
        {
            var ls = await _unitOfWork.FileAttachmentRepository.GetByIdAsync(dto.FileAttachmentId);

            if (ls != null)
            {
                _mapper.Map(dto, ls);
                await _unitOfWork.FileAttachmentRepository.UpdateAsync(ls);
            }
            return new ResultMessageDto() { Message = "Item is updated successfully", Id = ls.FileAttachmentId };
        }

        public async Task<ApiItemResponse<FileAttachmentDto>> GetAll(Pageable pageable)
        {

            var items = await _FileAttachmentRepository.GetPageable(pageable);

            var apiItemResponse = new ApiItemResponse<FileAttachmentDto>
            {
                Data = _mapper.Map<List<FileAttachmentDto>>(items.Content),

                Meta = new Meta
                {
                    Pagination = _mapper.Map<Pagination>(items)
                }
            };

            return apiItemResponse;
        }

        public async Task<IReadOnlyList<FileAttachmentDto>> GetList()
        {
            var list = _mapper.Map<List<FileAttachmentDto>>(await _unitOfWork.FileAttachmentRepository.GetAsync());
            return list;
        }

        public async Task<ApiDetailResponse<FileAttachmentDto>> GetById(int id)
        {
            var item = await _unitOfWork.FileAttachmentRepository.GetByIdAsync(id);

            var apiItemResponse = new ApiDetailResponse<FileAttachmentDto>
            {
                Data = _mapper.Map<FileAttachmentDto>(item)
            };

            return apiItemResponse;
        }

        //public ApiDetailResponse<List<LookUpReadModel>> GetLetterServices(string language)
        //{
        //    try
        //    {
        //        var ho = _lookUpRepository.GetLetterServices(language);
        //        var how = _mapper.Map<List<LookUpReadModel>>(ho);
        //        var apiItemResponse = new ApiDetailResponse<List<LookUpReadModel>>
        //        {
        //            Data = how
        //        };
        //        return apiItemResponse;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw new Exception(ex.Message);
        //    }
        //}
    }
}