using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
    public record ChoiceDto(
             int ChoiceId,
            string Text,
            bool IsCorrect



);
}
