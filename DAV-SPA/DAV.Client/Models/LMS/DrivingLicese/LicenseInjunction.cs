


using DAV.Client.Models.VMS.VMSSetting;
using Models.VMS;
using System.ComponentModel.DataAnnotations;

public class LicenseInjunction 
{
	public int LicenseInjunctionId { get; set; }
	public StatusOfInjunction? InjunctionStatus { get; set; }
	public TypesOfLiftingInjunction? LiftingTypes { get; set; }
	public DateTime? InjunctionDate { get; set; }
	public DateTime? InjunctionLetterReceptionDate { get; set; }
	public string? InjunctionReferenceNumber { get; set; }
	public string? InjunctionLetterNumber { get; set; }
	public bool IsInjunctionApproved { get; set; } = false;
	public string? InjunctionApprovedBy { get; set; }
	public DateTime? InjunctionLiftedDate { get; set; }
	public DateTime? InjunctionLiftedReceivedDate { get; set; }
	public string? InjunctionLiftedReferenceNumber { get; set; }
	public string? InjunctionLiftedReceivedBy { get; set; }
	public string? InjunctionDuration { get; set; }
	public string? InjunctionRemark { get; set; }
	public string? InjunctionLiftingRemark { get; set; }
	public string? InjunctionLiftedApprovedBy { get; set; }
	public bool IsInjunctionLiftedApproved { get; set; } = false; // Default to false

	public int? practicalExamScore { get; set; } = 0;
	public DateTime? practicalExamDate { get; set; }
	public int? PracticalExamDay { get; set; }
	public int? PracticalExamMonth { get; set; }
	public int? PracticalExamYear { get; set; }
	public string? Appendix { get; set; }
	public int? InjunctionLiftedReceivedDay { get; set; }
	public int? InjunctionLiftedReceivedMonth { get; set; }
	public int? InjunctionLiftedReceivedYear { get; set; }
	public int? VehicleInjunctionReasonId { get; set; } = 0;
	public int LicenseId { get; set; }
	public int? ThirdPartyRegistrationId { get; set; } = 0;
	public int? LicenseTypeId { get; set; }
	public int? LicenseLevelId { get; set; }
	public int? LetterHeaderId { get; set; }

	public int? ThirdPartyCategoryId { get; set; }

	public int? InjunctionDay { get; set; }

	public int? InjunctionMonth { get; set; }

	public int? InjunctionYear { get; set; }

	public int? InjunctionLiftedDay { get; set; }

	public int? InjunctionLiftedMonth { get; set; }

	public int? InjunctionLiftedYear { get; set; }
	public int? InjunctionLetterReceptionDay { get; set; }

	public int? InjunctionLetterReceptionMonth { get; set; }

	public int? InjunctionLetterReceptionYear { get; set; }
    public string? CreatedBy { get; set; } = string.Empty;
    public string? ModifiedBy { get; set; }
    public string? CreatedByFullName { get; set; }
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    public DateTime? ModifiedDate { get; set; }


}
public enum StatusOfInjunction
{
	Injunction,
	InjunctionLifted
}
public enum TypesOfLiftingInjunction
{
	LiftByThirdPart,
	ByApproval,
	ByPracticalExam

}








