namespace DAV.Domain.ReadModel
{

    public class UserReportGroupReadModel
    {
        public string Category { get; set; } = default!;

        public ICollection<UserReportUserReadModel> Users { get; set; } = new List<UserReportUserReadModel>();
    }

    public class UserReportUserReadModel
    {
        public string UserName { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsLocked { get; set; } = false;

        public ICollection<UserReportUserRoleReadModel> UserRoles { get; set; } = new List<UserReportUserRoleReadModel>();
    }
    public class UserReportUserRoleReadModel
    {
        public string RoleName { get; set; } = default!;
    }
}
