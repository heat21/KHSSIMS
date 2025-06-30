using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.LMS.Examination
{
	//IExamCatogryRepository

	public interface IChoiceRepository : IGenericRepository<Choice>
	{
		Task<Page<Choice>> GetPageable(Pageable pageable);
	}
}

