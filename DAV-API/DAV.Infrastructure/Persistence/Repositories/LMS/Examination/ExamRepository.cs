using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.Settings;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using System.Linq.Expressions;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination
{
    public class ExamRepository : GenericRepository<Exam>, IExamRepository
    {
        private readonly DaVDbContext _context;

        public ExamRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public Task CreateExamAsync(object latestExam)
        {
            throw new NotImplementedException();
        }

        public Task<Exam> GetLatestExamByApplicantIdAsync(int applicantId)
        {
            throw new NotImplementedException();
        }

        public async Task<Page<Exam>> GetPageable(Pageable pageable)
        {
            var list = new List<Exam>();

            list = await _context.Exams.ToListAsync();

            return list.UsePageable(pageable);
        }
        public async Task<List<Exam>> GetFilteredAsync(ExamResultSearchDto searchDto)
        {
            var query = _context.Set<Exam>().AsQueryable();

            if (searchDto.ApplicantId.HasValue)
            {
                query = query.Where(v => v.ApplicantId == searchDto.ApplicantId.Value);
            }
            //if (searchDto.ExamDate.HasValue)
            //{
            //    query = query.Where(v => v.ExamDate == searchDto.ExamDate.Value);
            //}

            //if (searchDto.ExamDate.HasValue)
            //{
            //    var targetDateTime = searchDto.ExamDate.Value;
            //    query = query.Where(v =>
            //        v.ExamDate >= targetDateTime.AddSeconds(-1) &&
            //        v.ExamDate <= targetDateTime.AddSeconds(1));
            //}
            if (searchDto.ExamDate.HasValue)
            {
                query = query.Where(v => v.ExamDate.Date == searchDto.ExamDate.Value.Date);
            }

            var pagedQuery = query
                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize);
            //if (!string.IsNullOrEmpty(searchDto.KebeleName))
            //{
            //    query = query.Where(v => v.KebeleName.Contains(searchDto.KebeleName));
            //}

            //if (!string.IsNullOrEmpty(searchDto.LocalLanguageFristName))
            //{
            //    query = query.Where(v => v.LocalLanguageFristName.Contains(searchDto.LocalLanguageFristName));
            //}

            //if (searchDto.EntryDate.HasValue)
            //{
            //    query = query.Where(v => v.CreatedDate == searchDto.EntryDate.Value.Date);
            //}

            return await query.ToListAsync();
        }
        public async Task<IReadOnlyList<Exam>> GetGeneratingByLicenseTypeId(int applicantId, int licenseTypeId)
        {
            // Query to get all schedules where the applicant has taken an exam with the specified LicenseTypeId
            return await _context.Exams
                .Where(schedule => schedule.ApplicantId == applicantId && schedule.LicenseTypeId == licenseTypeId)
                .ToListAsync();
        }

        public async Task<List<Exam>> GetPendingRequestsAsync()
        {
            return await _context.Exams
                .Where(e => e.IsRequestSent && !e.IsApproved) // Filter pending exams (request sent but not approved)
                .Include(e => e.ApplicantId)                   // Ensure Applicant is loaded
                .Include(e => e.ApplicantExamSchedule)       // Ensure ApplicantExamSchedule is loaded
                .ThenInclude(aes => aes.ExamSchedule)        // Ensure ExamSchedule is loaded (if needed)
                .ToListAsync();
        }
        public async Task<List<Exam>> GetExamsByApplicantIdAsync(int applicantId)
        {
            return await _context.Exams
                .Where(e => e.ApplicantId == applicantId)
                .ToListAsync();
        }

        public async Task<Exam> ApproveExamAsync(int examId)
        {
            var exam = await _context.Exams
                .Include(e => e.ApplicantId)          // Correct navigation property
                .Include(e => e.ApplicantExamSchedule) // Correct navigation property
                .FirstOrDefaultAsync(e => e.ExamId == examId);

            if (exam != null)
            {
               
                exam.IsApproved = true;
                exam.ApprovalDate = DateTime.Now;

                // Generate questions here

                await _context.SaveChangesAsync();
            }
            return exam;
        }
      

        public async Task<List<Exam>> GetExamHistoryByApplicantIdAsync(int applicantId)
        {
            return await _context.Exams
                .Where(e => e.ApplicantId == applicantId)
                .ToListAsync();
        }
        public async Task<IReadOnlyList<Exam>> GetApprovedExamsAsync(DateTime cutoffDate)
        {
            return await _context.Exams
                .Where(e => e.RequestDate >= cutoffDate)
                .Where(e => e.IsRequestSent)
                .Where(e => e.IsApproved)
                .ToListAsync();
        }
    }
}
