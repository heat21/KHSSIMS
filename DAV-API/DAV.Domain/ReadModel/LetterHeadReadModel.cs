using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.ReadModel
{
	public class LetterHeadReadModel
	{
		public int LetterHeaderId { get; set; }
		public required string Title { get; set; }
		public required string LocalLanguageTitle { get; set; }
		public string? PhysicalAddress { get; set; }
		public string? ZipCode { get; set; }
		public string? Fax { get; set; }
		public string? PhoneNumber { get; set; }
		public string? EmailAddress { get; set; }
		public string? WebsiteUrl { get; set; }
		//public required string Logo { get; set; }
	}
}
