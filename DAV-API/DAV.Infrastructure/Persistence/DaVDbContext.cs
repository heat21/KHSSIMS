using DAV.Domain.Models;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.VMS.VMSSetting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Serialization;
using System.Security.Principal;
using static DAV.Infrastructure.Persistence.VMSConfiguration;
using static DAV.Infrastructure.Persistence.GMSConfiguration;
using DAV.Domain.Models.Settings;
using static DAV.Infrastructure.Persistence.SettingConfiguration;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS;
using DAV.Domain.Models.TMS;
using YourNamespace.EntityConfigurations;
using static DAV.Domain.Models.VMS.VehicleRegistration;
using DAV.Domain.Models.Auth;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.GMSSetting;
using static TrainingCenterConfiguration;
using DAV.Client.Models.LMS.Examination;

namespace DAV.Infrastructure.Persistence
{
    public partial class DaVDbContext : DbContext
    {
        public DaVDbContext()
        {
        }
        public DaVDbContext(DbContextOptions<DaVDbContext> options)
                  : base(options)
        {
        }
        public DbSet<CurriculumCourse> CurriculumCourses { get; set; }
        public virtual DbSet<SubjectPassMark> SubjectPassMarks { get; set; }
        public virtual DbSet<PromotionPolicy> PromotionPolicys { get; set; }
        public virtual DbSet<FiscalYear> FiscalYears { get; set; }
        public virtual DbSet<Semester> Semesters { get; set; }
        public virtual DbSet<Period> Periods { get; set; }
        public virtual DbSet<AccidentCause> AccidentCauses { get; set; } = null!;
        public virtual DbSet<VehiclePriceEstimation> VehiclePriceEstimation { get; set; }
        public virtual DbSet<AccidentType> AccidentTypes { get; set; } = null!;
        public virtual DbSet<VehicleRegistration> VehicleRegistration { get; set; } = null!;
        public virtual DbSet<FileAttachment> FileAttachments { get; set; }
        public virtual DbSet<VehicleOwnershipTransfer> VehicleOwnershipTransfer { get; set; }
        public virtual DbSet<InspectorRegistration> InspectorRegistration { get; set; }
        public virtual DbSet<AnnualInspection> AnnualInspection { get; set; }
        public virtual DbSet<AnnualInspectionforSpecialCase> AnnualInspectionforSpecialCase { get; set; }
        public virtual DbSet<VehicleTransferOut> VehicleTransferOut { get; set; }

        public virtual DbSet<VehicleOwnershipCertificate> VehicleOwnershipCertificate { get; set; }
        public virtual DbSet<VehicleModel> VehicleModels { get; set; }
        public virtual DbSet<VehicleInspection> VehicleInspection { get; set; }
		public virtual DbSet<VehicleInspectionReason> VehicleInspectionReason { get; set; }
		public virtual DbSet<VehicleInjunctionReason> VehicleInjunctionReasons { get; set; }
        public virtual DbSet<VehicleInjunction> VehicleInjunction { get; set; }
        public virtual DbSet<GlobalOperationLog> GlobalOperationLog { get; set; }

        public virtual DbSet<ThirdPartyRegistration> ThridPartyRegistration { get; set; }
        public virtual DbSet<ThirdPartyCategory> ThridPartyCategory { get; set; }
        public virtual DbSet<PlateNumberReturn> PlateNumberReturn { get; set; }
        public virtual DbSet<PlateNumberIssuance> PlateNumberIssuance { get; set; }
        public virtual DbSet<LetterService> LetterService { get; set; }
        public virtual DbSet<InspectionCheckList> InspectionCheckLists { get; set; }
        public virtual DbSet<DutyFreeVehicleService> DutyFreeVehicleService { get; set; }
        public virtual DbSet<ServiceType> ServiceType { get; set; }
        public virtual DbSet<PlateSize> PlateSize { get; set; }
        public virtual DbSet<InflationAdjustment> InflationAdjustment { get; set; }
        public virtual DbSet<DepreciationAdjustment> DepreciationAdjustment { get; set; }
        public virtual DbSet<CountryMade> CountryMade { get; set; }
        public virtual DbSet<CompanyMade> CompanyMade { get; set; }
        public virtual DbSet<GarageFileAttachment> GarageFileAttachments { get; set; }

        public virtual DbSet<InspectionInstitution> InspectionInstitutions { get; set; }
        public virtual DbSet<InspectionTechnician> InspectionTechnicians { get; set; }
        public virtual DbSet<InspectionInstitutionRegistration> InspectionInstitutionRegistration { get; set; }
        public virtual DbSet<TrainingCenterRegistration> TrainingCenterRegistration { get; set; }
        public virtual DbSet<TrainingCenterFileAttachment> TrainingCenterFileAttachment { get; set; }
        public virtual DbSet<InspectorTechnicianRegistration> InspectorTechnicianRegistration { get; set; }
        public virtual DbSet<VehiclePriceEstimationReason>VehiclePriceEstimationReason { get; set; }
        public virtual DbSet<VehicleType>VehicleType { get; set; }
        public virtual DbSet<VehiclePlateCategory>VehiclePlateCategory { get; set; }
        public virtual DbSet<Minor>Minor { get; set; }
        public virtual DbSet<Major>Major { get; set; }
        public virtual DbSet<LetterType> LetterType { get; set; }
        public virtual DbSet<EducationLevel> EducationLevel { get; set; }
        public virtual DbSet<LetterHeader> LetterHeader { get; set; }
        public virtual DbSet<LetterTemplates>LetterTemplates { get; set; }
        public virtual DbSet<LetterRequestingRegistration> LetterRequestingRegistration { get; set; }
        public virtual DbSet<Country> Country{ get; set; }
        public virtual DbSet<Region>Region { get; set; }
        public virtual DbSet<Zone> Zone { get; set; }
        public virtual DbSet<Wereda>Wereda { get; set; }
        public virtual DbSet<Kebele> Kebele { get; set; }
        public virtual DbSet<Owner> Owner { get; set; }
        public virtual DbSet<PaymentOrder> PaymentOrder { get; set; }
        public virtual DbSet<PaymentOrderDetail> PaymentOrderDetail { get; set; }
        public virtual DbSet<PaymentOrderType> PaymentOrderType { get; set; }
        public virtual DbSet<AreaofWork> AreaofWork { get; set; }
        public virtual DbSet<ManPower> ManPower { get; set; }
        public virtual DbSet<GarageType> GarageType { get; set; }
        public virtual DbSet<Material> Material { get; set; }

        public virtual DbSet<Applicant> Applicants { get; set; } = null!;
        public virtual DbSet<ApplicantAdditionalLicense> ApplicantAdditionalLicenses { get; set; } = null!;
        public virtual DbSet<ApplicantDocument> ApplicantDocuments { get; set; } = null!;
        public virtual DbSet<LicenseDocumentAttachment> LicenseDocumentAttachments { get; set; } = null!;
        public virtual DbSet<Notification> Notifications { get; set; }
        public virtual DbSet<License> licenses { get; set; }
        public virtual DbSet<LicensePrintLog> LicensePrintLog { get; set; }
        public virtual DbSet<LicenseInjunction> licenseInjunctions { get; set; }
        public virtual DbSet<LicenseRenewal> LicenseRenewals { get; set; }
        public virtual DbSet<LicenseLevel> LicenseLevels { get; set; }
        public virtual DbSet<LicenseType> LicenseTypes { get; set; }
        public virtual DbSet<InjunctionType> InjunctionTypes { get; set; }
        public virtual DbSet<AdditionalLicense> AdditionalLicenses { get; set; }
        public virtual DbSet<Exam> Exams { get; set; }
        public virtual DbSet<ExamCode> ExamCodes { get; set; }
        public virtual DbSet<ExamPlace> ExamPlaces { get; set; }
        public virtual DbSet<PracticalExam> PracticalExams { get; set; }
        public virtual DbSet<ExamDetail> ExamDetails { get; set; }
        public virtual DbSet<ExamSettingCategory> ExamSettingCategories { get; set; }
        public virtual DbSet<QuestionCategory> QuestionCategories { get; set; }
        public virtual DbSet<ExamSetting> ExamSettings { get; set; }
        public virtual DbSet<ExamSchedule> ExamSchedules { get; set; }
        public virtual DbSet<ApplicantExamSchedule> ApplicantExamSchedules { get; set; }
        public virtual DbSet<ExamShift> ExamShifts { get; set; }
        public virtual DbSet<Examiner> Examiners { get; set; }
        public virtual DbSet<ExaminerTwo> ExaminerTwos { get; set; }
        public virtual DbSet<Question> Questions { get; set; }
        public virtual DbSet<Choice> Choices { get; set; }
        public virtual DbSet<Incident> Incidents { get; set; }
        public virtual DbSet<IncidentDocument> IncidentDocuments { get; set; }
        public virtual DbSet<Penalty> Penalties { get; set; }
        public virtual DbSet<WantedDriver> WantedDrivers { get; set; }
        public virtual DbSet<WantedVehicle> WantedVehicles { get; set; }
        public virtual DbSet<TrainingCenter> TrainingCenters { get; set; }

        //public class ApplicationDbContext : DbContext
        //{
        //    public DbSet<VehicleInspection> VehicleInspections { get; set; }
        //    public DbSet<VehicleModel> VehicleModels { get; set; }

        //    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        //        : base(options)
        //    {
        //    }
        //}
        #region Auth
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {  
            modelBuilder.ApplyConfiguration(new CurriculumCourseConfig());
            modelBuilder.ApplyConfiguration(new SubjectPassMarkConfig());
            modelBuilder.ApplyConfiguration(new PromotionPolicyConfig());
            modelBuilder.ApplyConfiguration(new FiscalYearConfig());
            modelBuilder.ApplyConfiguration(new SemesterConfig());
        
            modelBuilder.ApplyConfiguration(new AccidentTypeConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleRegistrationConfiguration());
            modelBuilder.ApplyConfiguration(new FileAttachmentConfiguration());
            modelBuilder.ApplyConfiguration(new GarageFileAttachmentConfiguration());
            modelBuilder.ApplyConfiguration(new VehiclePriceEstimationConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleOwnershipTransferConfiguration());
            modelBuilder.ApplyConfiguration(new InspectorRegistrationConfiguration());

            modelBuilder.ApplyConfiguration(new VehicleOwnershipCertificateConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleModelConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleTransferOutConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleInspectionConfiguration());
			modelBuilder.ApplyConfiguration(new VehicleInspectionReasonConfiguration());
			modelBuilder.ApplyConfiguration(new VehicleInjunctionReasonConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleInjunctionConfiguration());
            modelBuilder.ApplyConfiguration(new GlobalOperationLogConfiguration());

            modelBuilder.ApplyConfiguration(new ThridPartyRegistrationConfiguration());
            modelBuilder.ApplyConfiguration(new ThirdPartyCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new PlateNumberReturnConfiguration());
            modelBuilder.ApplyConfiguration(new PlateNumberIssuanceConfiguration());
            modelBuilder.ApplyConfiguration(new LetterServiceConfiguration());
            modelBuilder.ApplyConfiguration(new InspectionCheckListConfiguration());
            modelBuilder.ApplyConfiguration(new AnnualInspectionforSpecialCaseVehicleConfiguration());
            modelBuilder.ApplyConfiguration(new DutyFreeVehicleServiceConfiguration());
            modelBuilder.ApplyConfiguration(new ServiceTypeConfiguration());
            modelBuilder.ApplyConfiguration(new PlateSizeConfiguration());
            modelBuilder.ApplyConfiguration(new InflationAdjustmentConfiguration());
            modelBuilder.ApplyConfiguration(new DepreciationAdjustmentConfiguration());
            modelBuilder.ApplyConfiguration(new CountryMadeConfiguration());
            modelBuilder.ApplyConfiguration(new CompanyMadeConfiguration());
            modelBuilder.ApplyConfiguration(new InspectionInstitutionRegistrationConfiguration());
            modelBuilder.ApplyConfiguration(new InspectorTechnicianRegistrationConfiguration());
            modelBuilder.ApplyConfiguration(new VehiclePriceEstimationReasonConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleTypeConfiguration());
            modelBuilder.ApplyConfiguration(new MinorConfiguration());
            modelBuilder.ApplyConfiguration(new VehiclePlateCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new MajorConfiguration());
            modelBuilder.ApplyConfiguration(new LetterHeaderConfiguration());
            modelBuilder.ApplyConfiguration(new LetterTypeConfiguration());//LetterHeaderConfiguration
            modelBuilder.ApplyConfiguration(new LetterTemplatesConfiguration());
            modelBuilder.ApplyConfiguration(new LetterRequestingRegistrationConfiguration());
            modelBuilder.ApplyConfiguration(new CountryConfiguration());
            modelBuilder.ApplyConfiguration(new RegionConfiguration());
            modelBuilder.ApplyConfiguration(new ZoneConfiguration());
            modelBuilder.ApplyConfiguration(new WeredaConfiguration());
            modelBuilder.ApplyConfiguration(new KebeleConfiguration());
            modelBuilder.ApplyConfiguration(new OwnerConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentOrderConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentOrderDetailConfiguration());
            //License Management System
            modelBuilder.ApplyConfiguration(new ApplicantConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicantDocumentConfiguration());
            modelBuilder.ApplyConfiguration(new NotificationConfiguration());
            modelBuilder.ApplyConfiguration(new LicenseConfiguration());
            modelBuilder.ApplyConfiguration(new LicensePrintLogConfiguration());
            modelBuilder.ApplyConfiguration(new LicenseLevelConfiguration());
            modelBuilder.ApplyConfiguration(new LicenseTypeConfiguration());
            modelBuilder.ApplyConfiguration(new LicenseInjunctionConfiguration());
            modelBuilder.ApplyConfiguration(new InjunctionTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ExamConfiguration());
           // modelBuilder.ApplyConfiguration(new ExamCodeConfiguration());
            modelBuilder.ApplyConfiguration(new ExamDetailConfiguration());
            modelBuilder.ApplyConfiguration(new ExamScheduleConfiguration());
            modelBuilder.ApplyConfiguration(new ExamShiftConfiguration());

            modelBuilder.ApplyConfiguration(new ExamCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new ExamSettingConfiguration());
            modelBuilder.ApplyConfiguration(new QuestionConfiguration());
            modelBuilder.ApplyConfiguration(new ChoiceConfiguration());
            modelBuilder.ApplyConfiguration(new IncidenteConfiguration());
            modelBuilder.ApplyConfiguration(new IncidenteConfiguration());
            modelBuilder.ApplyConfiguration(new IncidentDocumentConfiguration());
            modelBuilder.ApplyConfiguration(new PenaltyConfiguration());
            modelBuilder.ApplyConfiguration(new WantedDriverConfiguration());
            modelBuilder.ApplyConfiguration(new WantedVehicleConfiguration());
            modelBuilder.ApplyConfiguration(new TrainingCenterConfiguration());


            #region Auth
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
            modelBuilder.ApplyConfiguration(new RoleEntityConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleEntityConfiguration());
            #endregion

        }
    }
}

