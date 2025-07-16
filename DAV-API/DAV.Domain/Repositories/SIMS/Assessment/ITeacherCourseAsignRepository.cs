using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Repositories;

public interface ITeacherCourseAssignRepository : IGenericRepository<TeacherCourseAssign>

{
	Task<Page<TeacherCourseAssign>> GetPageable(Pageable pageable);
}
