using DAV.Domain.Models.Settings;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class OwnerDto : AuditableDto
    {

		public int OwnerId { get; set; }
		public string? FristName { get; set; }
		public string? MiddleName { get; set; }
		public string? LastName { get; set; }
		public string? LocalLanguageFristName { get; set; }
		public string? LocalLanguageMiddleName { get; set; }
		public string? LocalLanguageLastName { get; set; }
		public string? Profession { get; set; }
		public Gender? Gender { get; set; }
		public string? HouseNumber { get; set; }
		public required string PhoneNumber { get; set; } = string.Empty;
		public string? SecondaryPhoneNumber { get; set; }
		public  string? EmailAddress { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool? IsVerified { get; set; }

        public string? OwnerPhoto { get; set; }
        public OwnerType OwnerType { get; set; }
        public string? GroupName { get; set; }
        public string? GroupLocalName { get; set; }
        public string? OrganizationName { get; set; }
		public string? OrganizationLocalName { get; set; }
		public string? POBox { get; set; }
		public string? Website { get; set; }
		public string? Fax { get; set; }
		public string? BrandName { get; set; }
		public string? TinNo { get; set; }
		public string? Remark { get; set; }
        public string? KebeleName { get; set; }
        public string? GovernmentBodyOwnerName { get; set; }
		public string? GovernmentBodyOwnerLocalName { get; set; }

        public string? ServiceNumber{ get; set; }
        public int CountryId { get; set; }
        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int WeredaId { get; set; }
        public int? KebeleId { get; set; }
		public int VehicleRegistrationId { get; set; }
		public bool IsOwnerChangining { get; set; }=false;
		public bool IsOwnerTransfer { get; set; }=false;


	}
	public enum OwnerType
    {
        Individual,
        Company,
        Government,
		Group
    }
}
