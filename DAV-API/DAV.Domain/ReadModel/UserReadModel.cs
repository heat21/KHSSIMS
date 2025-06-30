namespace DAV.Domain.ReadModel
{
    public class UserReadModel
    {
        public required string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public List<string>? Permissions { get; set; } = new();
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool IsLocked { get; set; } = false;
    }
}
