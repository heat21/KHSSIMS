using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.Settings
{
    public class LetterTemplates : Auditable
    {
        public int LetterTemplatesId { get; set; }  
        public string? ArticleOne {  get; set; }
        public string? ArticleTwo { get; set; }
        public string? ArticleThree { get; set; }
        public string? ArticleFour { get; set; }
        public string? ArticleFive { get; set; }
        public string? ArticleSix { get; set; }
        public string? ArticleSeven { get; set; }
        public bool IsEnjoinedNotIssue { get; set; }
        public bool IsDutyFreeNotIssue { get; set; }

        public int LetterRequestingRegistrationId { get; set; }
        public virtual LetterRequestingRegistration LetterRequestingRegistration { get; set; }
       



    }

}
