

namespace DAV.Client.Models.Settings
{
    public class LetterRequestingRegistration// : Auditable
    {
        public int LetterRequestingRegistrationId {  get; set; }
        public string? Code { get; set; }
        public required string Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
}
