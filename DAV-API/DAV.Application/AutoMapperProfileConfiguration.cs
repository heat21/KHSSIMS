using AutoMapper;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos;
using DAV.Application.Dtos.Auth;
using DAV.Application.Dtos.GMS;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.DrivingLicenseDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.LMS;
using DAV.Application.Dtos.TMS;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS;
using DAV.Domain.Models.TMS;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.Settings;
using DAV.Domain.Models.Settings;
using static DAV.Domain.Models.VMS.VehicleRegistration;
using DAV.Domain.Models.Auth;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.GMSSetting;
using DAV.Client.Models.LMS.Examination;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;

namespace DAV.Application
{
    public class AutoMapperProfileConfiguration : Profile
    {
        public AutoMapperProfileConfiguration()
            : this("MyProfile")
        {
        }

        protected AutoMapperProfileConfiguration(string profileName)
            : base(profileName)
        {
            CreateMap<PromotionPolicyDto, PromotionPolicy>().ReverseMap();
            CreateMap<Page<PromotionPolicy>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<CurriculumCourseDto, CurriculumCourse>().ReverseMap();
            CreateMap<Page<CurriculumCourse>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<SubjectPassMarkDto, SubjectPassMark>().ReverseMap();
            CreateMap<Page<SubjectPassMark>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<FiscalYearDto, FiscalYear>().ReverseMap();
            CreateMap<Page<FiscalYear>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PeriodDto, Period>().ReverseMap();
            CreateMap<Page<Period>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<SemesterDto, Semester>().ReverseMap();
            CreateMap<Page<Semester>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<AccidentCauseDto, AccidentCause>().ReverseMap();
            CreateMap<Page<AccidentCause>, Pagination>().BeforeMap((s, d) =>
                {
                    d.PageNumber = s.PageNumber;
                    d.PageSize = s.PageSize;
                    d.TotalPages = s.TotalPages;
                    d.TotalItems = s.TotalItems;
                });
           
            CreateMap<AccidentTypeDto, AccidentType>().ReverseMap();
            CreateMap<Page<AccidentType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
			CreateMap<GlobalOperationLogDto, GlobalOperationLog>().ReverseMap();
			CreateMap<Page<GlobalOperationLog>, Pagination>().BeforeMap((s, d) =>
			{
				d.PageNumber = s.PageNumber;
				d.PageSize = s.PageSize;
				d.TotalPages = s.TotalPages;
				d.TotalItems = s.TotalItems;
			});

			CreateMap<UserRegisterDto, User>().ReverseMap();
            CreateMap<Page<UserReadModel>, Pagination>()
             .BeforeMap((s, d) =>
             {
                 d.PageNumber = s.PageNumber;
                 d.PageSize = s.PageSize;
                 d.TotalPages = s.TotalPages;
                 d.TotalItems = s.TotalItems;
             }).ReverseMap();

			CreateMap<AreaofWorkDto, AreaofWork>().ReverseMap();
			CreateMap<Page<AreaofWork>, Pagination>()
			 .BeforeMap((s, d) =>
			 {
				 d.PageNumber = s.PageNumber;
				 d.PageSize = s.PageSize;
				 d.TotalPages = s.TotalPages;
				 d.TotalItems = s.TotalItems;
			 }).ReverseMap();

			CreateMap<MaterialDto, Material>().ReverseMap();
			CreateMap<Page<Material>, Pagination>()
			 .BeforeMap((s, d) =>
			 {
				 d.PageNumber = s.PageNumber;
				 d.PageSize = s.PageSize;
				 d.TotalPages = s.TotalPages;
				 d.TotalItems = s.TotalItems;
			 }).ReverseMap();
            
            CreateMap<ManPowerDto, ManPower>().ReverseMap();
			CreateMap<Page<ManPower>, Pagination>()
			 .BeforeMap((s, d) =>
			 {
				 d.PageNumber = s.PageNumber;
				 d.PageSize = s.PageSize;
				 d.TotalPages = s.TotalPages;
				 d.TotalItems = s.TotalItems;
			 }).ReverseMap();

			CreateMap<GarageTypeDto, GarageType>().ReverseMap();
			CreateMap<Page<GarageType>, Pagination>()
			 .BeforeMap((s, d) =>
			 {
				 d.PageNumber = s.PageNumber;
				 d.PageSize = s.PageSize;
				 d.TotalPages = s.TotalPages;
				 d.TotalItems = s.TotalItems;
			 }).ReverseMap();

			CreateMap<RoleEditDto, Role>().ReverseMap();
			CreateMap<Page<RoleReadModel>, Pagination>()
			 .BeforeMap((s, d) =>
			 {
				 d.PageNumber = s.PageNumber;
				 d.PageSize = s.PageSize;
				 d.TotalPages = s.TotalPages;
				 d.TotalItems = s.TotalItems;
			 }).ReverseMap();

			CreateMap<VehicleRegistrationDto, VehicleRegistration>().ReverseMap();
            CreateMap<Page<VehicleRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });CreateMap<VehicleTransferOutDto, VehicleTransferOut>().ReverseMap();
            CreateMap<Page<VehicleTransferOut>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<FileAttachmentDto, FileAttachment>().ReverseMap();
            CreateMap<Page<FileAttachment>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<GarageFileAttachmentDto, GarageFileAttachment>().ReverseMap();
            CreateMap<Page<GarageFileAttachment>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<AnnualInspectionforSpecialCaseDto, AnnualInspectionforSpecialCase>().ReverseMap();
            CreateMap<Page<AnnualInspectionforSpecialCase>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<VehiclePriceEstimationDto, VehiclePriceEstimation>().ReverseMap();
            CreateMap<Page<VehiclePriceEstimation>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<VehicleOwnershipTransferDto, VehicleOwnershipTransfer>().ReverseMap();
            CreateMap<Page<VehicleOwnershipTransfer>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<VehicleOwnershipCertificateDto, VehicleOwnershipCertificate>().ReverseMap();
            CreateMap<Page<VehicleOwnershipCertificate>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<VehicleInspectionDto, VehicleInspection>().ReverseMap();
            CreateMap<Page<VehicleInspection>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<AnnualInspectionDto, AnnualInspection>().ReverseMap();
            CreateMap<Page<AnnualInspection>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<VehicleInspectionReasonDto, VehicleInspectionReason>().ReverseMap();
			CreateMap<Page<VehicleInspectionReason>, Pagination>().BeforeMap((s, d) =>
			{
				d.PageNumber = s.PageNumber;
				d.PageSize = s.PageSize;
				d.TotalPages = s.TotalPages;
				d.TotalItems = s.TotalItems;
			});
			CreateMap<VehicleInjunctionReasonDto, VehicleInjunctionReason>().ReverseMap();
            CreateMap<Page<VehicleInjunctionReason>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<InspectorRegistrationDto, InspectorRegistration>().ReverseMap();
            CreateMap<Page<InspectorRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<VehicleInjunctionDto, VehicleInjunction>().ReverseMap();
            CreateMap<Page<VehicleInjunction>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PlateNumberReturnDto, PlateNumberReturn>().ReverseMap();
            CreateMap<Page<PlateNumberReturn>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PlateNumberIssuanceDto, PlateNumberIssuance>().ReverseMap();
            CreateMap<Page<PlateNumberIssuance>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LetterServiceDto, LetterService>().ReverseMap();
            CreateMap<Page<LetterService>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<EducationLevelDto, EducationLevel>().ReverseMap();
            CreateMap<Page<EducationLevel>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<DutyFreeVehicleServiceDto, DutyFreeVehicleService>().ReverseMap();
            CreateMap<Page<DutyFreeVehicleService>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<VehicleModelDto, VehicleModel>().ReverseMap();
            CreateMap<Page<VehicleModel>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ThirdPartyRegistrationDto, ThirdPartyRegistration>().ReverseMap();
            CreateMap<Page<ThirdPartyRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ThirdPartyCategoryDto, ThirdPartyCategory>().ReverseMap();
            CreateMap<Page<ThirdPartyCategory>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ServiceTypeDto, ServiceType>().ReverseMap();
            CreateMap<Page<ServiceType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PlateSizeDto, PlateSize>().ReverseMap();
            CreateMap<Page<PlateSize>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<InspectionCheckListDto, InspectionCheckList>().ReverseMap();
            CreateMap<Page<InspectionCheckList>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<InflationAdjustmentDto, InflationAdjustment>().ReverseMap();
            CreateMap<Page<InflationAdjustment>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<DepreciationAdjustmentDto, DepreciationAdjustment>().ReverseMap();
            CreateMap<Page<DepreciationAdjustment>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<CountryMadeDto, CountryMade>().ReverseMap();
            CreateMap<Page<Country>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<CompanyMadeDto, CompanyMade>().ReverseMap();
            CreateMap<Page<CompanyMade>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<InspectionInstitutionDto, InspectionInstitution>().ReverseMap();
            CreateMap<Page<InspectionInstitution>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<InspectionTechnicianDto, InspectionTechnician>().ReverseMap();
            CreateMap<Page<InspectionTechnician>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<InspectionInstitutionRegistrationDto, InspectionInstitutionRegistration>().ReverseMap();
            CreateMap<Page<InspectionInstitutionRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            }); 
            CreateMap<TrainingCenterRegistrationDto, TrainingCenterRegistration>().ReverseMap();
            CreateMap<Page<TrainingCenterRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });        
            CreateMap<TrainingCenterFileAttachmentDto, TrainingCenterFileAttachment>().ReverseMap();
            CreateMap<Page<TrainingCenterFileAttachment>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<InspectorTechnicianRegistrationDto, InspectorTechnicianRegistration>().ReverseMap();
            CreateMap<Page<InspectorTechnicianRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            // License Management System
            CreateMap<VehiclePriceEstimationReasonDto, VehiclePriceEstimationReason>().ReverseMap();
            CreateMap<Page<VehiclePriceEstimationReason>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });

            CreateMap<VehicleTypeDto, VehicleType>().ReverseMap();
            CreateMap<Page<VehicleType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });

            CreateMap<VehiclePlateCategoryDto, VehiclePlateCategory>().ReverseMap();
            CreateMap<Page<VehiclePlateCategory>, Pagination>()
             .BeforeMap((s, d) =>
             {
                 d.PageNumber = s.PageNumber;
                 d.PageSize = s.PageSize;
                 d.TotalPages = s.TotalPages;
                 d.TotalItems = s.TotalItems;
             }).ReverseMap();

            CreateMap<MinorDto, Minor>().ReverseMap();
            CreateMap<Page<Minor>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<MajorDto, Major>().ReverseMap();
            CreateMap<Page<Major>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ZoneDto, Zone>().ReverseMap();
            CreateMap<Page<Zone>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<WeredaDto, Wereda>().ReverseMap();
            CreateMap<Page<Wereda>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<RegionDto, Region>().ReverseMap();
            CreateMap<Page<Region>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<CountryDto, Country>().ReverseMap();
            CreateMap<Page<Country>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<KebeleDto, Kebele>().ReverseMap();
            CreateMap<Page<Kebele>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LetterRequestingRegistrationDto, LetterRequestingRegistration>().ReverseMap();
            CreateMap<Page<LetterRequestingRegistration>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LetterTemplatesDto, LetterTemplates>().ReverseMap();
            CreateMap<Page<LetterTemplates>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LetterTypeDto, LetterType>().ReverseMap();
            CreateMap<Page<LetterType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LetterHeaderDto, LetterHeader>().ReverseMap();
            CreateMap<Page<LetterHeader>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<OwnerDto, Owner>().ReverseMap();
            CreateMap<Page<Owner>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PaymentOrderDto, PaymentOrder>().ReverseMap();
            CreateMap<Page<PaymentOrder>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PaymentOrderTypeDto, PaymentOrderType>().ReverseMap();
            CreateMap<Page<PaymentOrderType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            }); 
            CreateMap<PaymentOrderDetailDto, PaymentOrderDetail>().ReverseMap();
            CreateMap<Page<PaymentOrderDetail>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ApplicantDto, Applicant>().ReverseMap();
            CreateMap<Page<Applicant>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ApplicantAdditionalLicenseDto, ApplicantAdditionalLicense>().ReverseMap();
            CreateMap<Page<ApplicantAdditionalLicense>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ApplicantDocumentDto, ApplicantDocument>().ReverseMap();
            CreateMap<Page<ApplicantDocument>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });    
            CreateMap<LicenseDocumentAttachmentDto, LicenseDocumentAttachment>().ReverseMap();
            CreateMap<Page<LicenseDocumentAttachment>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<NotificationDto, Notification>().ReverseMap();
            CreateMap<Page<Notification>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ApplicantExamScheduleDto, ApplicantExamSchedule>().ReverseMap();
            CreateMap<Page<ApplicantExamSchedule>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamShiftDto, ExamShift>().ReverseMap();
            CreateMap<Page<ExamShift>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamCodeDto, ExamCode>().ReverseMap();
            CreateMap<Page<ExamCode>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PracticalExamDto, PracticalExam>().ReverseMap();
            CreateMap<Page<PracticalExam>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamPlaceDto, ExamPlace>().ReverseMap();
            CreateMap<Page<ExamPlace>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExaminerDto, Examiner>().ReverseMap();
            CreateMap<Page<Examiner>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExaminerTwoDto, ExaminerTwo>().ReverseMap();
            CreateMap<Page<Examiner>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LicenseDto, License>().ReverseMap();
            CreateMap<Page<License>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });   
            CreateMap<LicenseInjunctionDto, LicenseInjunction>().ReverseMap();
            CreateMap<Page<LicenseInjunction>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LicenseRenewalDto, LicenseRenewal>().ReverseMap();
            CreateMap<Page<LicenseRenewal>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LicenseLevelDto, LicenseLevel>().ReverseMap();
            CreateMap<Page<LicenseLevel>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<AdditionalLicenseDto, AdditionalLicense>().ReverseMap();
            CreateMap<Page<AdditionalLicense>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LicenseTypeDto, LicenseType>().ReverseMap();
            CreateMap<Page<LicenseType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<InjunctionTypeDto, InjunctionType>().ReverseMap();
            CreateMap<Page<InjunctionType>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamDto, Exam>().ReverseMap();
            CreateMap<Page<Exam>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamDetailDto, ExamDetail>().ReverseMap();
            CreateMap<Page<ExamDetail>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamScheduleDto, ExamSchedule>().ReverseMap();
            CreateMap<Page<ExamSchedule>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamSettingDto, ExamSetting>().ReverseMap();
            CreateMap<Page<ExamSetting>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamSettingCategoryDto, ExamSettingCategory>().ReverseMap();
            CreateMap<Page<ExamSettingCategory>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<QuestionDto, Question>().ReverseMap();
            CreateMap<Page<Question>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamAnswerDto, Question>().ReverseMap();
            CreateMap<Page<Question>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<QuestionCategoryDto, QuestionCategory>().ReverseMap();
            CreateMap<Page<QuestionCategory>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<ExamQuestionDto, Question>().ReverseMap(); 
            CreateMap<Page<Question>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap< ExamQuestionChoiceDto, Question> ().ReverseMap();
            CreateMap<Page<Question>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<IncidentDto, Incident>().ReverseMap();
            CreateMap<Page<Incident>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<IncidentDocumentDto, IncidentDocument>().ReverseMap();
            CreateMap<Page<IncidentDocument>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<PenaltyDto, Penalty>().ReverseMap();
            CreateMap<Page<Penalty>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<WantedDriverDto, WantedDriver>().ReverseMap();
            CreateMap<Page<WantedDriver>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<WantedVehicleDto, WantedVehicle>().ReverseMap();
            CreateMap<Page<WantedVehicle>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<TrainingCenterDto, TrainingCenter>().ReverseMap();
            CreateMap<Page<TrainingCenter>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });
            CreateMap<LicensePrintLogDto, LicensePrintLog>().ReverseMap();
            CreateMap<Page<LicensePrintLog>, Pagination>().BeforeMap((s, d) =>
            {
                d.PageNumber = s.PageNumber;
                d.PageSize = s.PageSize;
                d.TotalPages = s.TotalPages;
                d.TotalItems = s.TotalItems;
            });

        }
    }

}



