using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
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

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination
{
    public class PracticalExamRepository : GenericRepository<PracticalExam>, IPracticalExamRepository
    {
        private readonly DaVDbContext _context;

        public PracticalExamRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task<IReadOnlyList<PracticalExam>> GetMostRecent()
        {
            return await _context.PracticalExams
                .OrderByDescending(v => v.CreatedDate)
                .Take(15) // Adjust this if you need more than one recent record
                .ToListAsync();
        }
        public Task CreateExamAsync(object latestExam)
        {
            throw new NotImplementedException();
        }



        public async Task<Page<PracticalExam>> GetPageable(Pageable pageable)
        {
            var list = new List<PracticalExam>();

            list = await _context.PracticalExams.ToListAsync();

            return list.UsePageable(pageable);
        }
        public async Task<List<PracticalExam>> GetFilteredAsync(PracticaSearchDto searchDto)
        {
            var query = _context.Set<PracticalExam>().AsQueryable();

            if (searchDto.ApplicantId.HasValue)
            {
                query = query.Where(v => v.ApplicantId == searchDto.ApplicantId.Value);
            }
            //if (!string.IsNullOrEmpty(searchDto.FirstName))
            //{
            //    query = query.Where(v => v.FirstName.Contains(searchDto.FirstName));
            //}
            //if (!string.IsNullOrEmpty(searchDto.MiddleName))
            //{
            //    query = query.Where(v => v.MiddleName.Contains(searchDto.MiddleName));
            //}
            //if (!string.IsNullOrEmpty(searchDto.LastName))
            //{
            //    query = query.Where(v => v.LastName.Contains(searchDto.LastName));
            //}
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

        public async Task<List<PracticalExam>> GetExamsByApplicantIdAsync(int applicantId)
        {
            return await _context.PracticalExams
                .Where(pe => pe.ApplicantId == applicantId)
                .OrderByDescending(pe => pe.ExamDate) // Optional: order by exam date
                .ToListAsync();
        }
    }
}
