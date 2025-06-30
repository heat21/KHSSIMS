using DAV.Domain.Common;
using DAV.Domain.Models.VMS.VMSSetting;
using DAV.Domain.Models.VMS;

namespace DAV.Domain.Models.VMS
{
	public class PlateNumberIssuance : Auditable
	{
		public int PlateNumberIssuanceId { get; set; }
		public PlateState PlateState { get; set; }
		public required string PlateNumber { get; set; }
		public DateTime PlateNumberIssuanceDate { get; set; } = DateTime.Now;
		public DateTime PlateNumberReturnDate { get; set; } = DateTime.Now;
		public string? FullPlateNumber { get; set; } 
		public DateTime? ActualPlateNumberReturnDate { get; set; } 
		public string? ReceivedBy { get; set; }
		public string? ReturnedBy { get; set; }
		public bool? IsReturned { get; set; } 
		public bool? IsTemporary { get; set; } 

		// Relationships
		public int MajorId { get; set; }
		public virtual Major? Major { get; set; }
		public int? VehicleRegistrationId { get; set; }
		//public virtual VehicleRegistration? VehicleRegistration { get; set; }
		public int VehiclePlateCategoryId { get; set; }
		public virtual VehiclePlateCategory? VehiclePlateCategory { get; set; }
		public int PlateSizeId { get; set; }
		public virtual PlateSize PlateSize { get; set; }
        public int? LetterHeaderId { get; set; }
        public  string? ServiceNumber { get; set; }
        public int? VehicleInspectionId { get; set; }
		public bool? IsChanginingPlate { get; set; }

        public bool IsPlateLost { get; set; }
        public string? LetterNumber { get; set; }
        public DateTime? LetterAcceptedDate { get; set; }

        public LetterReciever? LetterReciever { get; set; }
        public TypeofPlateLost? TypeofPlateLost { get; set; }




    }
    public enum LetterReciever
    {
        PressCompany,
        Notice,
        publicServiceproduction

    }
    public enum TypeofPlateLost
    {
        Front,
        Rare,
        Both

    }


    public enum PlateState
	{
		PlateIssuance,
		PlateReturn
	}
}
