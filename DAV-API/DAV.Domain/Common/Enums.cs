using System.ComponentModel.DataAnnotations;

namespace DAV.Domain.Common;

public enum PaymentCategory
{
	Vehicle,
	Driver,
	License,
    QualityAssurance,
    SpecialCaseVehicle,
}
public enum PaymentSubCategory
{
    None = 0,
    //Applicant = 100,
    New_Applicant = 100,
    Fail_Theory_Exam = 101,
    Fail_Practical_Exam = 102,
    //License = 200,
    New_License = 200,
    Renewal_License = 201,
    Lost_License = 202,
    //Vehicle = 300
    Vehicle_Registration = 300,
    Inspection = 301,
    Annual_Inspection = 302,
    Ownership_Certificate = 303,
    Plate_Number = 304,
    Injunction = 305,
    Price_Estimation = 306,
    Training_Center = 401,
    Garage = 402,
    SpecialCaseVehicle = 501,
}
public enum PrintableLicenseType
{
	None = 0,
	New = 1,
	Renewal = 2
}

    public enum GradeLevel
    {
        [Display(Name = "Grade 9")] Grade9 = 9,
        [Display(Name = "Grade 10")] Grade10 = 10,
        [Display(Name = "Grade 11")] Grade11 = 11,
        [Display(Name = "Grade 12")] Grade12 = 12
    }

    // Optional: Extension methods for enum
    public static class GradeLevelExtensions
    {
        public static string ToFriendlyString(this GradeLevel gradeLevel)
        {
            return gradeLevel switch
            {
                GradeLevel.Grade9 => "Grade 9",
                GradeLevel.Grade10 => "Grade 10",
                GradeLevel.Grade11 => "Grade 11",
                GradeLevel.Grade12 => "Grade 12",
                _ => gradeLevel.ToString()
            };
        }
    }

public enum FiscalYearStatus
{
    Future,
    Open,
    Closed
}