using DAV.Domain.Repositories;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Repositories.Settings;
using DAV.Domain.Repositories.Setting;
using Microsoft.EntityFrameworkCore.Storage;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Domain.Repositories.SIMS.Assessment;
namespace DAV.Domain.Common.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    
    Task CompleteAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
    Task<int> CommittAsync();
    Task CommitAsync();
    Task<bool> boolCommitAsync();
   // Task<bool> StrictCommitAsync();
    Task RollbackAsync();
    public IClassRepository ClassRepository { get; }
    public ISectionRepository SectionRepository { get; }
    public IStudentSectionRepository StudentSectionRepository { get; }
    public IStudentCourseRegistrationRepository StudentCourseRegistrationRepository { get; }
    public IPromotionPolicyRepository PromotionPolicyRepository { get; }
    public ICurriculumCourseRepository CurriculumCourseRepository { get; }
    public ISubjectPassMarkRepository SubjectPassMarkRepository { get; }
    public IAcademicYearRepository AcademicYearRepository { get; }
    public IPeriodRepository PeriodRepository { get; }
    public ISemesterRepository SemesterRepository { get; }
    public IStudentBioRepository StudentBioRepository { get; }
    public IStudentBioDocumentRepository StudentBioDocumentRepository { get; }
    public IStudentWithDrawalRepository StudentWithDrawalRepository { get; }
    public IStudentRegistrationRepository StudentRegistrationRepository { get; }
    public IStudentReAdmissionRepository StudentReAdmissionRepository { get; }
    public IAssessmentTypeRepository AssessmentTypeRepository { get; }
	public IStudentAssessmentScoreRepository StudentAssessmentScoreRepository { get; }
	public IAssessmentRepository AssessmentRepository { get; }
	public ITeacherRepository TeacherRepository { get; }
	public ITeacherCourseAssignRepository TeacherCourseAssignRepository { get; }

	public IEducationLevelRepository EducationLevelRepository { get; }
    public ILetterRequestingRegistrationRepository LetterRequestingRegistrationRepository { get; }
    public ILetterTemplatesRepository LetterTemplatesRepository { get; }
    public ILetterTypeRepository LetterTypeRepository { get; }
    public ILetterHeaderRepository LetterHeaderRepository { get; }
    public IOwnerRepository OwnerRepository { get; }
	public IGlobalOperationLogRepository GlobalOperationLogRepository { get; }
  
  


    public IPaymentOrderRepository PaymentOrderRepository { get; }
    public IPaymentOrderDetailRepository PaymentOrderDetailRepository { get; }
    public IPaymentOrderTypeRepository PaymentOrderTypeRepository { get; }
    public ICountryRepository CountryRepository { get; }
    public IRegionRepository RegionRepository { get; }
    public IZoneRepository ZoneRepository { get; }
    public IWeredaRepository WeredaRepository { get; }
    public IKebeleRepository KebeleRepository { get; }
   
    //Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    //Task<IDbContextTransaction> BeginTransaction();
    //Task CommitAsync();



}

