using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class LetterHeaderDto
    {
        public int LetterHeaderId { get; set; }
        public required string Title { get; set; }
        public required string SubTitle { get; set; }
        public required string LocalLanguageTitle { get; set; }
        public required string LocalLanguageSubTitle { get; set; }
        public string? PhysicalAddress { get; set; }
        public string? ZipCode { get; set; }
        public string? Fax { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? WebsiteUrl { get; set; }
        public string Logo { get; set; }
        public string? ManagerSignature { get; set; }

		public IFormFile? LogoFile { get; set; }
		public IFormFile? ManagerSignatureFile { get; set; }
	}
}
