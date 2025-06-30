

namespace DAV.Client.Models.Settings
{
   public class LetterType
    {
        public int LetterTypeId { get; set; }
        public required string LetterTypeCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }

    }
}
