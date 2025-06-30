using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Client.Models.Auth
{
	public static class RoleCategoryConst
	{
		public static string VehicleManagementRoleCategory { get; } = "Vehicle Management";
		public static string GarageManagementRoleCategory { get; } = "Garage Management";
		public static string LicenseManagementRoleCategory { get; } = "License Management";
		public static string TrafficManagementRoleCategory { get; } = "Traffic Management";
		public static string GlobalRoleCategory { get; } = "Global";
        public static string VehicleInformationRoleCategory { get; } = "Vehicle Information";
        public static string GlobalOperationRolesCategory { get; } = "Global_Operation";


    }
    public static class VehicleManagementRoles
	{
		public static string VehicleRegistration { get; } = "Vehicle_Registration";
		public static string OwnerRegistration { get; } = "Owner_Registration";
		public static string PlateNumberIssue { get; } = "Plate_Number_Issue";
		public static string SpecialCaseVehicle { get; } = "Special_Case_Vehicle";
		public static string VehicleInspection { get; } = "Vehicle_Inspection";
		public static string VehicleInspectionChecker { get; } = "Vehicle_Inspection_Checker";
		public static string VehicleInspectionApprover { get; } = "Vehicle_Inspection_Approver";
        public static string AnnualVehicleInspection { get; } = "Annual_Vehicle_Inspection";
        public static string OwnershipCertificate { get; } = "Ownership_Certificate";
		public static string VehicleInjunction { get; } = "Vehicle_Injunction";
		public static string OwnershipTransfer { get; } = "Ownership_Transfer";
		public static string PriceEstimation { get; } = "Price_Estimation";
		public static string OwnereditName { get; } = "Owneredit_Name";
		public static string LetterService { get; } = "Letter_Service";
		public static string VehicleReport { get; } = "Vehicle_Report";
		public static string DocumentVerification { get; } = "Document_Verification";
        public static string VehicleRegistrationEdit { get; } = "VehicleRegistration_Edit";
        public static string OwnerEdit { get; } = "Owner_Edit";
        public static string PlateNumberIssuanceEdit { get; } = "PlateNumber_Edit";
        public static string InspectionEdit { get; } = "Inspection_Edit";
        public static string InspectorEdit { get; } = "Inspector_Edit";
        public static string AnualInspectionEdit { get; } = "AnualInspection_Edit";
        public static string OwnerShipCertificateEdit { get; } = "OwnerShipCertificate_Edit";
        public static string InjunctionEdit { get; } = "Injunction_Edit";
        public static string OwnerShipTransferEdit { get; } = "OwnerShipTransfer_Edit";
        public static string PriceIstimationEdit { get; } = "Estimation_Edit";
        public static string OwnereChange { get; } = "Owner_Change";


    }
    public static class GarageManagementRoles
	{
		public static string GarageInstitution { get; } = "Garage_Institution";
		public static string GarageTechnician { get; } = "Garage_Technician";
        public static string GMSSetting { get; } = "GMS_Setting";
    }

    public static class VehicleInformationRoles
    {
        public static string VehicleInformation { get; } = "Vehicle_Information";
    }
    public static class GlobalOperationRoles
    {
        public static string GlobalOperation { get; } = "Global_Operation";
    }

    public static class LicenseManagementRoles
	{
		public static string Applicant { get; } = "Applicant";
		public static string TrainingCenter { get; } = "Training_Center";
		public static string License { get; } = "License";
        public static string LicenseEdit { get; } = "License_Edit";
        public static string LicenseExpirationEdit { get; } = "License_Expiration_Edit";
        public static string ApplicantEdit { get; } = "Applicant_Edit";
        public static string ExamScheduleEdit { get; } = "ExamSchedule_Edit";
        public static string TrainingCenterEdit { get; } = "TrainingCenter_Edit";
        public static string PracticalExamEdit { get; } = "PracticalExam_Edit";
        public static string LicenseInjunctionEdit { get; } = "LicenseInjunction_Edit";
        public static string QuestionEdit { get; } = "Question_Edit";
        public static string LicenseRenewalEdit { get; } = "Renewal_Edit";
        public static string AdditionalLicenseEdit { get; } = "AdditionalLicense_Edit";
        public static string ApplicantAddtionlaLicemseEdit { get; } = "ApplicantAdditionalLicense_Edit";
        //public static string NewLicenseReport { get; } = "NewLicense_Report";
        //public static string LincenseInjunctionReport { get; } = "Injunction_Report";
        //public static string NewLicenseRenewalReport { get; } = "LicenseRenewal_Report";
        //public static string LicensereportByLevel { get; } = "LicenseReportByLevel_Report";
		//public static string Examination { get; } = "Examination";
		public static string Schedule { get; } = "Schedule";
		public static string ExamStart { get; } = "Exam_Start";
		public static string ExamApproval { get; } = "Exam_Approval";
		public static string Exam { get; } = "Exam";
		public static string ExamResult { get; } = "ExamResult";
		public static string Question { get; } = "Question";
        //public static string ExamReportByGender { get; } = "ExamReportByGender";
        //public static string ExamReportByTrainingCenter { get; } = "ExamReportByTrainingCenter";
        //public static string ExamReportMonthly { get; } = "ExamReportMonthly";
        //public static string ExamReportPassAndFail { get; } = "ExamReportPassAndFail";
        //public static string ExamReportExamFinish { get; } = "ExamReportExamFinish";
        //public static string ExamReportExamNotFinish { get; } = "ExamReportExamNotFinish";

    }
	public static class LicenseReportRoles
	{
		public static string NewLicenseReport { get; } = "NewLicense_Report";
		public static string LincenseInjunctionReport { get; } = "Injunction_Report";
		public static string NewLicenseRenewalReport { get; } = "LicenseRenewal_Report";
		public static string LicensereportByLevel { get; } = "LicenseReportByLevel_Report";
		public static string AllLicensereportBy { get; } = "AllLicense_Report";
	}
	public static class ExamReportRoles
	{
		public static string ExamReportByGender { get; } = "ExamReportByGender";
		public static string ExamReportByTrainingCenter { get; } = "ExamReportByTrainingCenter";
		public static string ExamReportMonthly { get; } = "ExamReportMonthly";
		public static string ExamReportPassAndFail { get; } = "ExamReportPassAndFail";
		public static string ExamReportExamFinish { get; } = "ExamReportExamFinish";
		public static string ExamReportExamNotFinish { get; } = "ExamReportExamNotFinish";
	}
	public static class TrafficManagementRoles   //ExamReportRoles
	{
		public static string Incident { get; } = "Incident";
		public static string Penality { get; } = "Penality";
		public static string WantedDriver { get; } = "Wanted_Driver";
		public static string WantedVehicle { get; } = "Wanted_Vehicle";
		
	}
	public static class GlobalRoles
	{
		public static string Admin { get; } = "Admin";
		public static string GlobalSetting { get; } = "Global_Setting";
		public static string VMSSetting { get; } = "VMS_Setting";
		public static string LicenseSetting { get; } = "License_Setting";
		public static string ExamSetting { get; } = "Exam_Setting";
		public static string UserSetting { get; } = "User_Setting";
		
		public static string Vehicle { get; } = "VehicleGlobal";
		public static string Garage { get; } = "GarageGlobal";

	}
	public static class PaymentRoles
	{
		public static string VehiclePayment { get; } = "Vehicle_Payment";
		public static string DriverPayment { get; } = "Driver_Payment";
		public static string LicensePayment { get; } = "License_Payment";
	}
	//public static class VehicleReportRoles
	//{
	//	public static string NewVehicleReport { get; } = "NewVehicle_Report";
	//	public static string TodoPlan { get; } = "Todo_Plan";
	
	//}
}
