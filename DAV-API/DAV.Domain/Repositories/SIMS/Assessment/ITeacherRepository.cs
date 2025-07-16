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
using DAV.Domain.Models.Settings;

public interface ITeacherRepository : IGenericRepository<Teacher>

{
	Task<Page<Teacher>> GetPageable(Pageable pageable);
}
