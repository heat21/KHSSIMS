using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAV.Application.Services.LMSSrvices.ExaminQuestionService
{
    public interface IExamQuestionService
    {
        Task<List<ExamQuestionDto>> GetExamQuestionsAsync();
        Task<IEnumerable<object>> GetList();
    }

}
