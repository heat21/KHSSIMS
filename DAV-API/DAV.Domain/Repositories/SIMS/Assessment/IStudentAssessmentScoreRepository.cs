using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Models.SIMS.StudentBio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.SIMS.Assessment
{
	public interface IStudentAssessmentScoreRepository:IGenericRepository<StudentAssessmentScore>
	{
		Task<List<StudentAssessmentScore>> GetByAssessmentIdAsync(int assessmentId);
		Task<StudentAssessmentScore?> FindAsync(int studentId, int assessmentId);
		Task<Page<StudentAssessmentScore>> GetPageable(Pageable pageable);
	}
}
