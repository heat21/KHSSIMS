using DAV.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Repositories;
using DAV.Infrastructure.Persistence.Repositories;
using DAV.Infrastructure.Persistence.Repositories.VMS;
using DAV.Infrastructure.Persistence.Repositories.Settings;
using DAV.Domain.Common.UnitOfWork;
using DAV.Domain.Repositories.VMS;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories.Settings;
using DAV.Domain.Repositories.Setting;
using Microsoft.EntityFrameworkCore.Storage;
using DAV.Domain.Repositories.GlobalSettingKSHSMS;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo;
using DAV.Domain.Repositories.SIMS.Assessment;
using DAV.Domain.Models.SIMS.Assessment;
namespace DAV.Infrastructure.Utility
{
	public class UnitOfWork : IUnitOfWork
	{
       
     
        private readonly DaVDbContext _context;
        public IClassRepository ClassRepository { get; }
        public ISectionRepository SectionRepository { get; }
        public IStudentSectionRepository StudentSectionRepository { get; }
        // Database contexts
        public IStudentCourseRegistrationRepository StudentCourseRegistrationRepository { get; }
        public ICurriculumCourseRepository CurriculumCourseRepository { get; }
        public IPromotionPolicyRepository PromotionPolicyRepository { get; }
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



        public ILetterRequestingRegistrationRepository LetterRequestingRegistrationRepository { get; }
		public ILetterTemplatesRepository LetterTemplatesRepository { get; }
		public ILetterTypeRepository LetterTypeRepository { get; }
		public ILetterHeaderRepository LetterHeaderRepository { get; }
		public IOwnerRepository OwnerRepository { get; }
	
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
	
		public UnitOfWork(DaVDbContext context)
		{
			_context = context;

            
        ClassRepository = new ClassRepository(_context);
        SectionRepository = new SectionRepository(_context);
        StudentSectionRepository = new StudentSectionRepository(_context);
        StudentCourseRegistrationRepository = new StudentCourseRegistrationRepository(_context);
        CurriculumCourseRepository = new CurriculumCourseRepository(_context);
        PromotionPolicyRepository = new PromotionPolicyRepository(_context);
        SubjectPassMarkRepository = new SubjectPassMarkRepository(_context);
        AcademicYearRepository = new AcademicYearRepository(_context);
        PeriodRepository = new PeriodRepository(_context);
        SemesterRepository = new SemesterRepository(_context);
            StudentBioRepository = new StudentBioRepository(_context);
            StudentBioDocumentRepository = new StudentBioDocumentRepository(_context);
            StudentWithDrawalRepository = new StudentWithDrawalRepository(_context);
            StudentRegistrationRepository = new StudentRegistrationRepository(_context);
            StudentReAdmissionRepository = new StudentReAdmissionRepository(_context);
            AssessmentTypeRepository = new AssessmentTypeRepository(_context);
            StudentAssessmentScoreRepository = new StudentAssessmentScoreRepository(_context);
            AssessmentRepository = new AssessmentRepository(_context);
            TeacherRepository = new TeacherRepository(_context);
            TeacherCourseAssignRepository = new TeacherCourseAssignRepository(_context);



            GlobalOperationLogRepository = new GlobalOperationLogRepository(_context);

			LetterRequestingRegistrationRepository = new LetterRequestingRegistrationRepository(_context);
			LetterTemplatesRepository = new LetterTemplatesRepository(_context);
			LetterHeaderRepository = new LetterHeaderRepository(_context);
			LetterTypeRepository = new LetterTypeRepository(_context);
			PaymentOrderRepository = new PaymentOrderRepository(_context);
			PaymentOrderDetailRepository = new PaymentOrderDetailRepository(_context);
			PaymentOrderTypeRepository = new PaymentOrderTypeRepository(_context);
			EducationLevelRepository = new EducationLevelRepository(_context);
			CountryRepository = new CountryRepository(_context);
			RegionRepository = new RegionRepository(_context);
			ZoneRepository = new ZoneRepository(_context);
			WeredaRepository = new WeredaRepository(_context);
			KebeleRepository = new KebeleRepository(_context);
			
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
