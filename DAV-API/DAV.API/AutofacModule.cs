using Autofac;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Application.Services.LookupServices;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Utility;
using DAV.Domain.Repositories.Auth;
using DAV.Infrastructure.Persistence.Repositories.Auth;
using DAV.Domain.Repositories.VMS;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using DAV.Application.Services.VMSServices;

using DAV.Infrastructure.Persistence.Repositories.Settings;
using DAV.Application.Services.Settings;
using DAV.Domain.Repositories.Settings;

using DAV.Application.Services.AuthServices;
using DAV.Domain.ReadModel;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Repositories.Setting;
using DAV.Application.Services.GlobalKSHSMSSettingService;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo;
using DAV.Application.Services.GMSServices;
using DAV.Application.Services.LMSSrvices.DrivingLicenseService;
using DAV.Application.Services.SIMS.StudentBio;
using DAV.Application.Services;
using DAV.Domain.Repositories.SIMS.Assessment;
using DAV.Application.Services.DAV.Application.Services;
namespace DAV.API.Extensions
{
    public class AutofacModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            //Generic 
            builder.RegisterGeneric(typeof(GenericRepository<>)).As(typeof(IGenericRepository<>));
            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>();

            //Repository
			builder.RegisterType<GlobalOperationLogRepository>().As<IGlobalOperationLogRepository>();

		
            builder.RegisterType<ClassRepository>().As<IClassRepository>();
            builder.RegisterType<SectionRepository>().As<ISectionRepository>();
            builder.RegisterType<StudentSectionRepository>().As<IStudentSectionRepository>();
            builder.RegisterType<AcademicYearRepository>().As<IAcademicYearRepository>();
            builder.RegisterType<SemesterRepository>().As<ISemesterRepository>();
            builder.RegisterType<StudentCourseRegistrationRepository>().As<IStudentCourseRegistrationRepository>();
            builder.RegisterType<PromotionPolicyRepository>().As<IPromotionPolicyRepository>();
            builder.RegisterType<CurriculumCourseRepository>().As<ICurriculumCourseRepository>();
            builder.RegisterType<StudentBioRepository>().As<IStudentBioRepository>();
            builder.RegisterType<StudentBioDocumentRepository>().As<IStudentBioDocumentRepository>();
            builder.RegisterType<StudentRegistrationRepository>().As<IStudentRegistrationRepository>();
            builder.RegisterType<StudentReAdmissionRepository>().As<IStudentReAdmissionRepository>();
            builder.RegisterType<StudentWithDrawalRepository>().As<IStudentWithDrawalRepository>();
            builder.RegisterType<AssessmentTypeRepository>().As<IAssessmentTypeRepository>();
            builder.RegisterType<AssessmentRepository>().As<IAssessmentRepository>();
            builder.RegisterType<StudentAssessmentScoreRepository>().As<IStudentAssessmentScoreRepository>();
            builder.RegisterType<TeacherRepository>().As<ITeacherRepository>();
            builder.RegisterType<TeacherCourseAssignRepository>().As<ITeacherCourseAssignRepository>();

            builder.RegisterType<LetterTypeRepository>().As<ILetterTypeRepository>();
            builder.RegisterType<LetterHeaderRepository>().As<ILetterHeaderRepository>();
            builder.RegisterType<LetterTemplatesRepository>().As<ILetterTemplatesRepository>();
            builder.RegisterType<LetterRequestingRegistrationRepository>().As<ILetterRequestingRegistrationRepository>();
            builder.RegisterType<CountryRepository>().As<ICountryRepository>();
            builder.RegisterType<RegionRepository>().As<IRegionRepository>();
            builder.RegisterType<KebeleRepository>().As<IKebeleRepository>();
            builder.RegisterType<ZoneRepository>().As<IZoneRepository>();
            builder.RegisterType<WeredaRepository>().As<IWeredaRepository>();
            builder.RegisterType<PaymentOrderRepository>().As<IPaymentOrderRepository>();
            builder.RegisterType<PaymentOrderTypeRepository>().As<IPaymentOrderTypeRepository>();
            builder.RegisterType<PaymentOrderDetailRepository>().As<IPaymentOrderDetailRepository>();

           ;

            builder.RegisterType<RefreshTokenRepository>().As<IRefreshTokenRepository>();
            builder.RegisterType<UserRepository>().As<IUserRepository>();
            builder.RegisterType<RoleRepository>().As<IRoleRepository>();
            builder.RegisterType<UserRoleRepository>().As<IUserRoleRepository>();
            builder.RegisterType<EducationLevelRepository>().As<IEducationLevelRepository>();

            builder.RegisterType<StudentBioService>().As<IStudentBioService>();
            builder.RegisterType<StudentBioDocumentService>().As<IStudentBioDocumentService>();
            builder.RegisterType<StudentRegistrationService>().As<IStudentRegistrationService>();
            builder.RegisterType<StudentReAdmissionService>().As<IStudentReAdmissionService>();
            builder.RegisterType<StudentWithDrawalService>().As<IStudentWithDrawalService>();
            builder.RegisterType<AssessmentTypeService>().As<IAssessmentTypeService>();
            builder.RegisterType<AssessmentService>().As<IAssessmentService>();
            builder.RegisterType<StudentAssessmentScoreService>().As<IStudentAssessmentScoreService>();
            builder.RegisterType<TeacherService>().As<ITeacherService>();
            builder.RegisterType<TeacherCourseAssignService>().As<ITeacherCourseAssignService>();


            //Services
            builder.RegisterType<GlobalOperationLogService>().As<IGlobalOperationLogService>();

			
          
           
            builder.RegisterType<ClassService>().As<IClassService>();
            builder.RegisterType<SectionService>().As<ISectionService>();
            builder.RegisterType<StudentSectionService>().As<IStudentSectionService>();
            builder.RegisterType<RegistrationService>().As<IRegistrationService>();
            builder.RegisterType<AcademicYearKSHSMSService>().As<IAcademicYearKSHSMSService>();
            builder.RegisterType<CurriculumCourseService>().As<ICurriculumCourseService>();
            builder.RegisterType<PromotionPolicyService>().As<IPromotionPolicyService>();
         
            builder.RegisterType<LetterTypeService>().As<ILetterTypeService>();
            builder.RegisterType<LetterHeaderService>().As<ILetterHeaderService>();
            builder.RegisterType<LetterTemplatesService>().As<ILetterTemplatesService>();
            builder.RegisterType<LetterRequestingRegistrationService>().As<ILetterRequestingRegistrationService>();
            builder.RegisterType<CountryService>().As<ICountryService>();
            builder.RegisterType<RegionService>().As<IRegionService>();
            builder.RegisterType<KebeleService>().As<IKebeleService>();
            builder.RegisterType<ZoneService>().As<IZoneService>();
            builder.RegisterType<WeredaService>().As<IWeredaService>();
            builder.RegisterType<PaymentOrderService>().As<IPaymentOrderService>();
            builder.RegisterType<PaymentOrderTypeService>().As<IPaymentOrderTypeService>();
            builder.RegisterType<PaymentOrderDetailService>().As<IPaymentOrderDetailService>();
            //License Management System
           
            builder.RegisterType<EducationLevelService>().As<IEducationLevelService>();
         
            #region Auth
            builder.RegisterType<UserService>().As<IUserService>();
            builder.RegisterType<RoleService>().As<IRoleService>();
            builder.RegisterType<UserRoleService>().As<IUserRoleService>();
            builder.RegisterType<AuthenticationService>().As<IAuthenticationService>();
            #endregion
        }
    }
}
