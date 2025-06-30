using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Domain.Repositories.LMS.Examination.Schedule;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination.Schedule
{


    public class ApplicantExamScheduleRepository : GenericRepository<ApplicantExamSchedule>, IApplicantExamScheduleRepository
    {
        private readonly DaVDbContext _context;

        public ApplicantExamScheduleRepository(DaVDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Page<ApplicantExamSchedule>> GetPageable(Pageable pageable)
        {
            var list = new List<ApplicantExamSchedule>();

            list = await _context.ApplicantExamSchedules.ToListAsync();

            return list.UsePageable(pageable);
        }
        public async Task<IReadOnlyList<ApplicantExamSchedule>> GetSchedulesByApplicantIdAndLicenseTypeId(int applicantId, int licenseTypeId)
        {
            // Query to get all schedules where the applicant has taken an exam with the specified LicenseTypeId
            return await _context.ApplicantExamSchedules
                .Where(schedule => schedule.ApplicantId == applicantId && schedule.LicenseTypeId == licenseTypeId)
                .ToListAsync();
        }


        public IQueryable<ApplicantExamSchedule> GetAll()
        {
            return _context.ApplicantExamSchedules.AsQueryable();
        }
        public async Task<List<ApplicantExamSchedule>> GetBySchedulesId(List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                Console.WriteLine("Ids list is empty or null.");
                return new List<ApplicantExamSchedule>();
            }

            Console.WriteLine("Ids list: " + string.Join(", ", ids)); // Log ids

            try
            {
                // Fetch all records from the table (not recommended for large datasets)
                var allSchedules = await _context.ApplicantExamSchedules.ToListAsync();
                Console.WriteLine($"Total records in ApplicantExamSchedules: {allSchedules.Count}");

                // Filter the records in memory based on the provided IDs
                var filteredSchedules = allSchedules.Where(s => ids.Contains(s.ExamScheduleId)).ToList();

                if (!filteredSchedules.Any())
                {
                    Console.WriteLine("No records found for the provided ids.");
                }
                else
                {
                    Console.WriteLine($"Found {filteredSchedules.Count} matching schedules.");
                }

                return filteredSchedules;
            }
            catch (Exception ex)
            {
                // Handle exceptions here for better debugging
                Console.WriteLine($"Error: {ex.Message}");
                return new List<ApplicantExamSchedule>(); // Or rethrow exception based on your error handling strategy
            }

        }

        public async Task<List<ApplicantExamSchedule>> GetByExamScheduleIdAsync(int examScheduleId)
        {
            return await _context.ApplicantExamSchedules
                .Include(aes => aes.Applicant) // make sure Applicant is included
                .Where(aes => aes.ExamScheduleId == examScheduleId)
                .ToListAsync();
        }


        public async Task<List<ApplicantExamScheduleGenderDto>> GetSchedulesWithGender()
        {
            return await (from aes in _context.Set<ApplicantExamSchedule>()
                          join a in _context.Set<Applicant>() on aes.ApplicantId equals a.ApplicantId
                          select new ApplicantExamScheduleGenderDto
                          {
                              ApplicantExamScheduleId = aes.ApplicantExamScheduleId,
                              ApplicantId = aes.ApplicantId,
                              Gender = a.Gender // Fetch gender from the Applicant table
                          }).ToListAsync();
        }
    }


}


