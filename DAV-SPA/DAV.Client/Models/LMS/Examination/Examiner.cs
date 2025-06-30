namespace DAV.Client.Models.LMS.Examination
{
    public class Examiner
    {
        public int ExaminerId { get; set; }

        public required string Name { get; set; }
        public string? Name2 { get; set; }
        public required string NameEnglish { get; set; }
    }
}
