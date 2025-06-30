using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using DAV.Infrastructure.Persistence.Repositories.Settings;
using DAV.Infrastructure.Persistence.Repositories.VMS.VMSSetting;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Repositories.VMS.VMSSetting;
using DAV.Infrastructure.Persistence.Repositories.VMS.Setting;
using DAV.Domain.Repositories.GMS;
using DAV.Infrastructure.Persistence.Repositories.GMS;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.LMS.ApplicantRegistration;
using DAV.Domain.Repositories.LMS.DrivingLicense;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Domain.Repositories.LMS;
using DAV.Domain.Repositories.TMS;
using DAV.Infrastructure.Persistence.Repositories.LMS.ApplicantRegistration;
using DAV.Infrastructure.Persistence.Repositories.LMS.DrivingLicense;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination;
using DAV.Infrastructure.Persistence.Repositories.LMS;
using DAV.Infrastructure.Persistence.Repositories.TMS;
using DAV.Domain.Repositories.Settings;
using DAV.Domain.Repositories.LMS.Examination.Schedule;
using DAV.Infrastructure.Persistence.Repositories.LMS.Examination.Schedule;
using DAV.Domain.Repositories.Setting;
using DAV.Domain.Models.GMSSetting;
using DAV.Infrastructure.Persistence.Repositories.GMSSetting;
using Microsoft.EntityFrameworkCore.Storage;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
namespace DAV.Infrastructure.Utility
{
	public class UnitOfWork : IUnitOfWork
	{
		// Database contexts
		private readonly DaVDbContext _context;
        public ICurriculumCourseRepository CurriculumCourseRepository { get; }
        public IPromotionPolicyRepository PromotionPolicyRepository { get; }
        public ISubjectPassMarkRepository SubjectPassMarkRepository { get; }

        public IAcademicYearRepository AcademicYearRepository { get; }
        public IPeriodRepository PeriodRepository { get; }
        public ISemesterRepository SemesterRepository { get; }
        public IAccidentCauseRepository AccidentCauseRepository { get; }
		public IAccidentTypeRepository AccidentTypeRepository { get; }
		public IFileAttachmentRepository FileAttachmentRepository { get; }
		public IGarageFileAttachmentRepository GarageFileAttachmentRepository { get; }
		public IVehicleRegistrationRepository VehicleRegistrationRepository { get; }//
		public IVehiclePriceEstimationRepository VehiclePriceEstimationRepository { get; }
		public IVehicleOwnershipTransferRepository VehicleOwnershipTransferRepository { get; }
		public IVehicleOwnershipCertificateRepository VehicleOwnershipCertificateRepository { get; }
		public IInspectorRegistrationRepository InspectorRegistrationRepository { get; }
		public IAnnualInspectionforSpecialCaseRepository AnnualInspectionforSpecialCaseRepository { get; }

		public IVehicleModelRepository VehicleModelRepository { get; }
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
		public IInspectionInstitutionRepository InspectionInstitutionRepository { get; }
		public IInspectionTechnicianRepository InspectionTechnicianRepository { get; }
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
		public IVehicleTransferOutRepository VehicleTransferOutRepository { get; }
		public IVehiclePlateCategoryRepository VehiclePlateCategoryRepository { get; }
		public IMinorRepository MinorRepository { get; }
		public IMajorRepository MajorRepository { get; }
		public ILetterRequestingRegistrationRepository LetterRequestingRegistrationRepository { get; }
		public ILetterTemplatesRepository LetterTemplatesRepository { get; }
		public ILetterTypeRepository LetterTypeRepository { get; }
		public ILetterHeaderRepository LetterHeaderRepository { get; }
		public IOwnerRepository OwnerRepository { get; }
		public IManPowerRepository ManPowerRepository { get; }
		public IGarageTypeRepository GarageTypeRepository { get; }
		public IAreaofWorkRepository AreaofWorkRepository { get; }
		public IMaterialRepository MaterialRepository { get; }
		public IGlobalOperationLogRepository GlobalOperationLogRepository { get; }

		public IPaymentOrderTypeRepository PaymentOrderTypeRepository { get; }
		public IPaymentOrderRepository PaymentOrderRepository { get; }
		public IPaymentOrderDetailRepository PaymentOrderDetailRepository { get; }
		public ICountryRepository CountryRepository { get; }
		public IEducationLevelRepository EducationLevelRepository { get; }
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
		public IAdditionalLicenseRepository AdditionalLicenseRepository { get; }
		public ILicenseLevelRepository LicenseLevelRepository { get; }
		public ILicenseTypeRepository LicenseTypeRepository { get; }
		public IInjunctionTypeRepository InjunctionTypeRepository { get; }
		public IExamRepository ExamRepository { get; }
		public IExaminerTwoRepository ExaminerTwoRepository { get; }
		public IExamPlaceRepository ExamPlaceRepository { get; }
		public IPracticalExamRepository PracticalExamRepository { get; }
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
		public IApplicantExamScheduleRepository ApplicantExamScheduleRepository { get; }
		public IExamShiftRepository ExamShiftRepository { get; }
		public IExaminerRepository ExaminerRepository { get; }
		public IExamCodeRepository ExamCodeRepository { get; }
		public UnitOfWork(DaVDbContext context)
		{
			_context = context;

          
        CurriculumCourseRepository = new CurriculumCourseRepository(_context);
        PromotionPolicyRepository = new PromotionPolicyRepository(_context);
        SubjectPassMarkRepository = new SubjectPassMarkRepository(_context);
        AcademicYearRepository = new AcademicYearRepository(_context);
        PeriodRepository = new PeriodRepository(_context);
        SemesterRepository = new SemesterRepository(_context);
        AccidentCauseRepository = new AccidentCauseRepository(_context);
			AccidentTypeRepository = new AccidentTypeRepository(_context);
			VehicleRegistrationRepository = new VehicleRegistrationRepository(_context);
			FileAttachmentRepository = new FileAttachmentRepository(_context);
			GarageFileAttachmentRepository = new GarageFileAttachmentRepository(_context);
			InspectorRegistrationRepository = new InspectorRegistrationRepository(_context);

			VehiclePriceEstimationRepository = new VehiclePriceEstimationRepository(_context);
			VehicleOwnershipTransferRepository = new VehicleOwnershipTransferRepository(_context);
			VehicleOwnershipCertificateRepository = new VehicleOwnershipCertificateRepository(_context);
			VehicleModelRepository = new VehicleModelRepository(_context);
			AnnualInspectionRepository = new AnnualInspectionRepository(_context);
			VehicleTransferOutRepository = new VehicleTransferOutRepository(_context);
            AnnualInspectionforSpecialCaseRepository = new AnnualInspectionforSpecialCaseRepository(_context);

			VehicleInspectionRepository = new VehicleInspectionRepository(_context);
			VehicleInspectionReasonRepository = new VehicleInspectionReasonRepository(_context);
			VehicleInjunctionRepository = new VehicleInjunctionRepository(_context);
			VehicleInjunctionReasonRepository = new VehicleInjunctionReasonRepository(_context);
			ThirdPartyRegistrationRepository = new ThirdPartyRegistrationRepository(_context);
			ThirdPartyCategoryRepository = new ThirdPartyCategoryRepository(_context);
			GlobalOperationLogRepository = new GlobalOperationLogRepository(_context);

			PlateNumberReturnRepository = new PlateNumberReturnRepository(_context);
			PlateNumberIssuanceRepository = new PlateNumberIssuanceRepository(_context);
			LetterServiceRepository = new LetterServiceRepository(_context);
			InspectionCheckListRepository = new InspectionCheckListRepository(_context);
			DutyFreeVehicleServiceRepository = new DutyFreeVehicleServiceRepository(_context);
			ServiceTypeRepository = new ServiceTypeRepository(_context);
			PlateSizeRepository = new PlateSizeRepository(_context);
			InflationAdjustmentRepository = new InflationAdjustmentRepository(_context);
			DepreciationAdjustmentRepository = new DepreciationAdjustmentRepository(_context);
			CountryMadeRepository = new CountryMadeRepository(_context);
			CompanyMadeRepository = new CompanyMadeRepository(_context);
			InspectionInstitutionRegistrationRepository = new InspectionInstitutionRegistrationRepository(_context);
            TrainingCenterRegistrationRepository = new TrainingCenterRegistrationRepository(_context);
            TrainingCenterFileAttachmentRepository = new TrainingCenterFileAttachmentRepository(_context);
			InspectorTechnicianRegistrationRepository = new InspectorTechnicianRegistrationRepository(_context);
			VehiclePriceEstimationReasonRepository = new VehiclePriceEstimationReasonRepository(_context);
			InspectionInstitutionRepository = new InspectionInstitutionRepository(_context);
			InspectionTechnicianRepository = new InspectionTechnicianRepository(_context);
			ManPowerRepository = new ManPowerRepository(_context);
			MaterialRepository = new MaterialRepository(_context);
			GarageTypeRepository = new GarageTypeRepository(_context);
			AreaofWorkRepository = new AreaofWorkRepository(_context);

			VehicleTypeRepository = new VehicleTypeRepository(_context);
			VehiclePlateCategoryRepository = new VehiclePlateCategoryRepository(_context);
			MinorRepository = new MinorRepository(_context);
			MajorRepository = new MajorRepository(_context);
			LetterRequestingRegistrationRepository = new LetterRequestingRegistrationRepository(_context);
			LetterTemplatesRepository = new LetterTemplatesRepository(_context);
			LetterHeaderRepository = new LetterHeaderRepository(_context);
			LetterTypeRepository = new LetterTypeRepository(_context);
			OwnerRepository = new OwnerRepository(_context);
			PaymentOrderRepository = new PaymentOrderRepository(_context);
			PaymentOrderDetailRepository = new PaymentOrderDetailRepository(_context);
			PaymentOrderTypeRepository = new PaymentOrderTypeRepository(_context);
			EducationLevelRepository = new EducationLevelRepository(_context);
			CountryRepository = new CountryRepository(_context);
			RegionRepository = new RegionRepository(_context);
			ZoneRepository = new ZoneRepository(_context);
			WeredaRepository = new WeredaRepository(_context);
			KebeleRepository = new KebeleRepository(_context);
			ApplicantRepository = new ApplicantRepository(_context);
			ApplicantAdditionalLicenseRepository = new ApplicantAdditionalLicenseRepository(_context);
			NotificationRepository = new NotificationRepository(_context);
			ApplicantDocumentRepository = new ApplicantDocumentRepository(_context);
			LicenseDocumentAttachmentRepository = new LicenseDocumentAttachmentRepository(_context);
			LicenseRepository = new LicenseRepository(_context);
			LicenseInjunctionRepository = new LicenseInjunctionRepository(_context);
			LicenseRenewalRepository = new LicenseRenewalRepository(_context);
			LicenseLevelRepository = new LicenseLevelRepository(_context);
			LicenseTypeRepository = new LicenseTypeRepository(_context);
			InjunctionTypeRepository = new InjunctionTypeRepository(_context);
			AdditionalLicenseRepository = new AdditionalLicenseRepository(_context);
			ExamRepository = new ExamRepository(_context);
			ExaminerTwoRepository = new ExaminerTwoRepository(_context);
			ExamCodeRepository = new ExamCodeRepository(_context);
			ExamPlaceRepository = new ExamPlaceRepository(_context);
			PracticalExamRepository = new PracticalExamRepository(_context);
			ExamDetailRepository = new ExamDetailRepository(_context);
			ExamScheduleRepository = new ExamScheduleRepository(_context);
			ApplicantExamScheduleRepository = new ApplicantExamScheduleRepository(_context);
			ExamShiftRepository = new ExamShiftRepository(_context);
			ExaminerRepository = new ExaminerRepository(_context);
			ExamSettingCategoryRepository = new ExamSettingCategoryRepository(_context);
			ExamSettingRepository = new ExamSettingRepository(_context);
			QuestionRepository = new QuestionRepository(_context);
			ChoiceRepository = new ChoiceRepository(_context);
			QuestionCategoryRepository = new QuestionCategoryRepository(_context);
			IncidentRepository = new IncidentRepository(_context);
			IncidentDocumentRepository = new IncidentDocumentRepository(_context);
			PenaltyRepository = new PenaltyRepository(_context);
			WantedDriverRepository = new WantedDriverRepository(_context);
			WantedVehicleRepository = new WantedVehicleRepository(_context);
			TrainingCenterRepository = new TrainingCenterRepository(_context);
			LicensePrintLogRepository = new LicensePrintLogRepository(_context);
		}
		private IDbContextTransaction _currentTransaction;
		public async Task<bool> SaveAsync()
		{

			using (var transaction = await _context.Database.BeginTransactionAsync())
			{
				try
				{
					CheckDisposed();
					await _context.SaveChangesAsync();
					transaction.Commit();
					return true;
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex);
					Console.WriteLine(ex.Message);
					UndoChangesOnDbContext();
					transaction.RollbackAsync();
					return false;
				}
			}

		}
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            _currentTransaction = await _context.Database.BeginTransactionAsync();
            return _currentTransaction;
        }
        public async Task<int> CommittAsync()
        {
            var result = await _context.SaveChangesAsync();
            if (_currentTransaction != null)
            {
                await _currentTransaction.CommitAsync();
                _currentTransaction = null;
            }
            return result;
        }

        //public void Rollback()
        //{
        //    _currentTransaction?.Rollback();
        //    _currentTransaction = null;
        //}
        public async Task<bool> boolCommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                if (_currentTransaction != null)
                {
                    await _currentTransaction.CommitAsync();
                }
                return true;
            }
            catch
            {
                RollbackAsync();
                return false;
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    _currentTransaction.Dispose();
                    _currentTransaction = null;
                }
            }
        }
        // For LicenseApplicantService (new strict commit)
        //public async Task<bool> StrictCommitAsync()
        //{
        //    if (_currentTransaction == null)
        //        throw new InvalidOperationException("No active transaction");

        //    try
        //    {
        //        await _context.SaveChangesAsync();
        //        await _currentTransaction.CommitAsync();
        //        return true;
        //    }
        //    catch
        //    {
        //        await RollbackAsync();
        //        return false;
        //    }
        //    finally
        //    {
        //        await _currentTransaction.DisposeAsync();
        //        _currentTransaction = null;
        //    }
        //}
        public async Task RollbackAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.RollbackAsync();
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
        // Implement SaveChangesAsync
        //public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        //{
        //    return await _context.SaveChangesAsync(cancellationToken);
        //}
        public async Task CompleteAsync()
		{
			await _context.SaveChangesAsync();
		}
		private void UndoChangesOnDbContext()
		{
			var changedEntries = _context.ChangeTracker.Entries().Where(e => e.State != EntityState.Unchanged).ToList();
			foreach (var entry in changedEntries)
			{
				switch (entry.State)
				{
					case EntityState.Modified:
						entry.CurrentValues.SetValues(entry.OriginalValues);
						entry.State = EntityState.Unchanged;
						break;
					case EntityState.Added:
						entry.State = EntityState.Detached;
						break;
					case EntityState.Deleted:
						entry.State = EntityState.Unchanged;
						break;
				}
			}

		}

		#region IDisposable Implementation

		protected bool _isDisposed = false;

		protected void CheckDisposed()
		{
			if (_isDisposed)
			{
				var ex = new ObjectDisposedException("The UnitOfWork is already disposed and cannot be used anymore.");
				Console.WriteLine(ex);
				throw ex;
			}
		}
		public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}
		protected virtual void Dispose(bool disposing)
		{
			if (!disposing) return;
			if (_context == null) return;

			// dispose the db context
			_context.Dispose();

			_isDisposed = true;
		}

		public Task CommitAsync()
		{
			throw new NotImplementedException();
		}

		~UnitOfWork()
		{
			Dispose(false);
		}

		#endregion
	}
}
