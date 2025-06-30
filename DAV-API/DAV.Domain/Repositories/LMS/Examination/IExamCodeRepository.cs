using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.Examination;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.LMS.Examination.Schedule;
using System.Linq.Expressions;

namespace DAV.Domain.Repositories.LMS.Examination
{
    public interface IExamCodeRepository : IGenericRepository<ExamCode>
    {


        Task<Page<ExamCode>> GetPageable(Pageable pageable);


    }
}
