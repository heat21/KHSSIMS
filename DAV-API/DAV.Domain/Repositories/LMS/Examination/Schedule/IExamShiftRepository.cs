using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.LMS.Examination.Schedule
{



    public interface IExamShiftRepository : IGenericRepository<ExamShift>
    {
        Task<Page<ExamShift>> GetPageable(Pageable pageable);
    }
}



