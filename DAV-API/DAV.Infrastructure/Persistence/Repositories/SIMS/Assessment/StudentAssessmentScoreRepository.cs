using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Repositories.SIMS.Assessment;
using DAV.Domain.Repositories.SIMS.StudentBIo;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.SIMS.StudentBIo
{
	public class StudentAssessmentScoreRepository : GenericRepository<StudentAssessmentScore>, IStudentAssessmentScoreRepository
	{
		private readonly DaVDbContext _context;

		public StudentAssessmentScoreRepository(DaVDbContext context) : base(context)
		{
			_context = context;
		}

		public async Task<Page<StudentAssessmentScore>> GetPageable(Pageable pageable)
		{
			var list = new List<StudentAssessmentScore>();

			list = await _context.StudentAssessmentScores.ToListAsync();

			return list.UsePageable(pageable);
		}

		public async Task<List<StudentAssessmentScore>> GetByAssessmentIdAsync(int assessmentId)
		{
			return await _context.StudentAssessmentScores
				.Where(s => s.AssessmentId == assessmentId)
				.ToListAsync();
		}

		public async Task<StudentAssessmentScore?> FindAsync(int studentId, int assessmentId)
		{
			return await _context.StudentAssessmentScores
				.FirstOrDefaultAsync(s => s.StudentRegistrationId == studentId && s.AssessmentId == assessmentId);
		}

	}
}
