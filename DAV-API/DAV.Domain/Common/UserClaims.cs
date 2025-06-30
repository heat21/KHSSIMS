using System.Collections.Generic;

namespace DAV.Domain.Common;

public class UserClaims
{
    public static string UserId { get; set; }
    public static string UserName { get; set; }
    //public static string Role { get; set; }
    public static List<string> Roles { get; set; }
    public static string FullName { get; set; }
}