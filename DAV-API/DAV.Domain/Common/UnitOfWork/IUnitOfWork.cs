using DAV.Domain.Repositories;
using DAV.Domain.Repositories.GMS;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Domain.Repositories.LMS;
using DAV.Domain.Repositories.TMS;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Repositories.VMS.VMSSetting;
using DAV.Domain.Repositories.Settings;
using DAV.Domain.Repositories.LMS.Examination.Schedule;
using DAV.Domain.Repositories.Setting;
using DAV.Domain.Models.GMSSetting;
using Microsoft.EntityFrameworkCore.Storage;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
namespace DAV.Domain.Common.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    public IAccidentCauseRepository AccidentCauseRepository { get; }
    public IAccidentTypeRepository AccidentTypeRepository { get; }
    public IFileAttachmentRepository FileAttachmentRepository { get; }
    public IGarageFileAttachmentRepository GarageFileAttachmentRepository { get; }
    Task CompleteAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task<int> CommittAsync();
    Task CommitAsync();
    Task<bool> boolCommitAsync();
   // Task<bool> StrictCommitAsync();
    Task RollbackAsync();
    public IPromotionPolicyRepository PromotionPolicyRepository { get; }
    public ICurriculumCourseRepository CurriculumCourseRepository { get; }
    public ISubjectPassMarkRepository SubjectPassMarkRepository { get; }
    public IAcademicYearRepository AcademicYearRepository { get; }
    public IPeriodRepository PeriodRepository { get; }
    public ISemesterRepository SemesterRepository { get; }
    public IInspectorRegistrationRepository InspectorRegistrationRepository { get; }

    public IVehicleRegistrationRepository VehicleRegistrationRepository { get; }//
    public IVehiclePriceEstimationRepository VehiclePriceEstimationRepository { get; }
    public IVehicleOwnershipTransferRepository VehicleOwnershipTransferRepository { get; }
    public IVehicleOwnershipCertificateRepository VehicleOwnershipCertificateRepository { get; }
    public IAnnualInspectionforSpecialCaseRepository AnnualInspectionforSpecialCaseRepository { get; }
    public IVehicleModelRepository VehicleModelRepository { get; }
    public IEducationLevelRepository EducationLevelRepository { get; }
    public IVehicleInspectionRepository VehicleInspectionRepository { get; }
    public IAnnualInspectionRepository AnnualInspectionRepository { get; }
    public IVehicleInspectionReasonRepository VehicleInspectionReasonRepository { get; }
	public IVehicleInjunctionRepository VehicleInjunctionRepository { get; }
    public IVehicleInjunctionReasonRepository VehicleInjunctionReasonRepository { get; }
    public IThirdPartyRegistrationRepository ThirdPartyRegistrationRepository { get; }
    public IThirdPartyCategoryRepository ThirdPartyCategoryRepository { get; }
    public IPlateNumberReturnRepository PlateNumberReturnRepository { get; }
    public IPlateNumberIssuanceRepository PlateNumberIssuanceRepository { get; }
    public ILetterServiceRepository LetterServiceRepository { get; }
    public IInspectionCheckListRepository InspectionCheckListRepository { get; }
    public IDutyFreeVehicleServiceRepository DutyFreeVehicleServiceRepository { get; }
    public IServiceTypeRepository ServiceTypeRepository { get; }
    public IPlateSizeRepository PlateSizeRepository { get; }
    public IInflationAdjustmentRepository InflationAdjustmentRepository { get; }
    public IDepreciationAdjustmentRepository DepreciationAdjustmentRepository { get; }
    public ICountryMadeRepository CountryMadeRepository { get; }
    public ICompanyMadeRepository CompanyMadeRepository { get; }
    public IInspectionInstitutionRegistrationRepository InspectionInstitutionRegistrationRepository { get; }
    public ITrainingCenterRegistrationRepository TrainingCenterRegistrationRepository { get; }
    public ITrainingCenterFileAttachmentRepository TrainingCenterFileAttachmentRepository { get; }
    public IInspectorTechnicianRegistrationRepository InspectorTechnicianRegistrationRepository { get; }
    public IVehiclePriceEstimationReasonRepository VehiclePriceEstimationReasonRepository { get; }
    public IVehicleTypeRepository VehicleTypeRepository { get; }
    public IVehiclePlateCategoryRepository VehiclePlateCategoryRepository { get; }
    public IMinorRepository MinorRepository { get; }
    public IMajorRepository MajorRepository { get; }
    public IVehicleTransferOutRepository VehicleTransferOutRepository { get; }
    public ILetterRequestingRegistrationRepository LetterRequestingRegistrationRepository { get; }
    public ILetterTemplatesRepository LetterTemplatesRepository { get; }
    public ILetterTypeRepository LetterTypeRepository { get; }
    public ILetterHeaderRepository LetterHeaderRepository { get; }
    public IOwnerRepository OwnerRepository { get; }
	public IGlobalOperationLogRepository GlobalOperationLogRepository { get; }
    public IInspectionInstitutionRepository InspectionInstitutionRepository { get; }
    public IInspectionTechnicianRepository InspectionTechnicianRepository { get; }
    public IManPowerRepository ManPowerRepository { get; }
    public IMaterialRepository MaterialRepository { get; }
    public IAreaofWorkRepository AreaofWorkRepository { get; }
    public IGarageTypeRepository GarageTypeRepository { get; }
  


    public IPaymentOrderRepository PaymentOrderRepository { get; }
    public IPaymentOrderDetailRepository PaymentOrderDetailRepository { get; }
    public IPaymentOrderTypeRepository PaymentOrderTypeRepository { get; }
    public ICountryRepository CountryRepository { get; }
    public IRegionRepository RegionRepository { get; }
    public IZoneRepository ZoneRepository { get; }
    public IWeredaRepository WeredaRepository { get; }
    public IKebeleRepository KebeleRepository { get; }
    public IApplicantRepository ApplicantRepository { get; }
    public IApplicantAdditionalLicenseRepository ApplicantAdditionalLicenseRepository { get; }
    public INotificationRepository NotificationRepository { get; }
    public IApplicantDocumentRepository ApplicantDocumentRepository { get; }
    public ILicenseDocumentAttachmentRepository LicenseDocumentAttachmentRepository { get; }
    public ILicenseRepository LicenseRepository { get; }
    public ILicensePrintLogRepository LicensePrintLogRepository { get; }
    public ILicenseInjunctionRepository LicenseInjunctionRepository { get; }
    public ILicenseRenewalRepository LicenseRenewalRepository { get; }
    public ILicenseLevelRepository LicenseLevelRepository { get; }
    public IAdditionalLicenseRepository AdditionalLicenseRepository { get; }
    public ILicenseTypeRepository LicenseTypeRepository { get; }
    public IInjunctionTypeRepository InjunctionTypeRepository { get; }
    public IExamRepository ExamRepository { get; }
    public IExamPlaceRepository ExamPlaceRepository { get; }
    public IPracticalExamRepository PracticalExamRepository { get; }
    public IApplicantExamScheduleRepository ApplicantExamScheduleRepository { get; }
    public IExamShiftRepository ExamShiftRepository { get; }
    public IExaminerRepository ExaminerRepository { get; }
    public IExamCodeRepository ExamCodeRepository { get; }
    public IExaminerTwoRepository ExaminerTwoRepository { get; }
    public IExamDetailRepository ExamDetailRepository { get; }
    public IExamScheduleRepository ExamScheduleRepository { get; }

    public IExamSettingCategoryRepository ExamSettingCategoryRepository { get; }
    public IExamSettingRepository ExamSettingRepository { get; }
    public IQuestionRepository QuestionRepository { get; }
    public IChoiceRepository ChoiceRepository { get; }
    public IQuestionCategoryRepository QuestionCategoryRepository { get; }
    public IIncidentRepository IncidentRepository { get; }
    public IIncidentDocumentRepository IncidentDocumentRepository { get; }
    public IPenaltyRepository PenaltyRepository { get; }
    public IWantedDriverRepository WantedDriverRepository { get; }
    public IWantedVehicleRepository WantedVehicleRepository { get; }
    public ITrainingCenterRepository TrainingCenterRepository { get; }
    //Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    //Task<IDbContextTransaction> BeginTransaction();
    //Task CommitAsync();



}

