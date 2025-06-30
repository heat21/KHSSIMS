using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination
{

    public class ExamScheduleRepository : GenericRepository<ExamSchedule>, IExamScheduleRepository
    {
        private readonly DaVDbContext _context;

        public ExamScheduleRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<ExamSchedule>> GetPageable(Pageable pageable)
        {
            var list = new List<ExamSchedule>();

            list = await _context.ExamSchedules.ToListAsync();

            return list.UsePageable(pageable);
        }
		public async Task<IEnumerable<ExamSchedule>> GetByExamTypeAsync(ExamType examType)
    {
        return await _context.ExamSchedules
            .Where(es => es.ExamType == examType)
            .ToListAsync();
    }
        // Task<List<ExamSchedule>> GetFilteredAsync(ExamScheduleSearchDto searchDto);
     
        public async Task<List<ExamSchedule>> GetFilteredAsync(ExamScheduleSearchDto searchDto)
        {
            var query = _context.Set<ExamSchedule>().AsQueryable();

            // Apply filters for ExamDate, ExamPlaceId, and ExamShiftId
            if (searchDto.ExamDate.HasValue)
            {
                query = query.Where(v => v.ExamDate == searchDto.ExamDate.Value);
            }
            if (searchDto.ExamPlaceId.HasValue)
            {
                query = query.Where(v => v.ExamPlaceId == searchDto.ExamPlaceId.Value);
            }
            if (searchDto.ExamShiftId.HasValue)
            {
                query = query.Where(v => v.ExamShiftId == searchDto.ExamShiftId.Value);
            }

            // Filter by ApplicantId using a join with ApplicantExamSchedule
            if (searchDto.ApplicantId.HasValue)
            {
                query = query
                    .Join(
                        _context.Set<ApplicantExamSchedule>(), // Join with ApplicantExamSchedule
                        examSchedule => examSchedule.ExamScheduleId, // Join condition: ExamScheduleId in ExamSchedule
                        applicantExamSchedule => applicantExamSchedule.ExamScheduleId, // Join condition: ExamScheduleId in ApplicantExamSchedule
                        (examSchedule, applicantExamSchedule) => new { ExamSchedule = examSchedule, ApplicantExamSchedule = applicantExamSchedule } // Projection
                    )
                    .Where(joined => joined.ApplicantExamSchedule.ApplicantId == searchDto.ApplicantId.Value) // Filter by ApplicantId
                    .Select(joined => joined.ExamSchedule); // Select only ExamSchedule records
            }

            return await query.ToListAsync();
        }
    }
}

