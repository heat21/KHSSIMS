using Microsoft.AspNetCore.Components.Forms;

namespace DAV.Client.Models.LMS.DrivingLicese
{
    public class LicensePhotoDto
    {
        public int LicenseId { get; set; }
        public string? Photo { get; set; }
        public string? FileName { get; set; }
        public long FileSize { get; set; } = 0;
        public IBrowserFile File { get; set; } // Keep this if the file is still necessary for uploading
    }
}
