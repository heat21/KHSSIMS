public class PlateNumberIssuanceDto
{
    public int PlateNumberIssuanceId { get; set; }
    public int VehiclePlateCategoryId { get; set; }
    public string PlateNumber { get; set; }
    public int MajorId { get; set; }
    public DateTime PlateNumberIssuanceDate { get; set; }
    public DateTime? PlateNumberReturnDate { get; set; }
}

public class MajorDto
{
    public int MajorId { get; set; }
    public string MajorCode { get; set; }
    public string Code { get; set; }
    public string LocalLanguageCode { get; set; }
}

public class VehiclePlateCategoryDto
{
    public int VehiclePlateCategoryId { get; set; }
    public string Description { get; set; }
}

public class ResultMessageDto
{
    public string Message { get; set; }
    public int? Id { get; set; }
}
