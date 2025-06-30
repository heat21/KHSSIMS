using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
  public class LetterTemplatesDto
    {
        public int LetterTemplatesId { get; set; }
        public string? ArticleOne { get; set; }
        public string? ArticleTwo { get; set; }
        public string? ArticleThree { get; set; }
        public string? ArticleFour { get; set; }
        public string? ArticleFive { get; set; }
        public string? ArticleSix { get; set; }
        public string? ArticleSeven { get; set; }
        public bool IsEnjoinedNotIssue { get; set; }
        public bool IsDutyFreeNotIssue { get; set; }
        public int LetterTypeId { get; set; }
        public int LetterRequestingRegistrationId { get; set; }
        
    }
}
