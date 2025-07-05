namespace DAV.Client.Models.Common
{
    public enum GradeLevel
    {
        Grade9,
        Grade10,
        Grade11,
        Grade12


    }
    public enum PaymentCategory
    {
        Vehicle = 0,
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
        SpecialCase = 501,
    }
}
