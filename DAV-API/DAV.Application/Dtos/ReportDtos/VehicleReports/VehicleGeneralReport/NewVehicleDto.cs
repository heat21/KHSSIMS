using DAV.Application.Dtos.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport
{
    public class NewVehicleDto
    {

        public DateTime? FromDate { get; set; }
        public DateTime? UpDate { get; set; }
        public int? UpDay { get; set; }
        public int? UpMonth { get; set; }
        public int? UpYear { get; set; }
        public int? FromDay { get; set; }
        public int? FromMonth { get; set; }
        public int? FromYear { get; set; }
        public VehicleSourceType? VehicleSourceType { get; set; }
        public InjunctionStatus? InjunctionStatus { get; set; }
        // public  int UserId { get; set; }
        public string? UserName { get; set; }
        public bool? IsTransfered { get; set; }
        public string? allowerdlicense { get; set; }


    }
    public enum VehicleSourceType
    {
        Declaration,
        Invoice,
        Auction,
        Transfer
    }
    public class NewEstimationDto
    {

        public DateTime? FromDate { get; set; }
        public DateTime? UpDate { get; set; }
        public int? UpDay { get; set; }
        public int? UpMonth { get; set; }
        public int? UpYear { get; set; }
        public int? FromDay { get; set; }
        public int? FromMonth { get; set; }
        public string? allowerdlicense { get; set; }

       
        public int? FromYear { get; set; }
        public VehicleSourceType? VehicleSourceType { get; set; }
        public InjunctionStatus? InjunctionStatus { get; set; }
        // public  int UserId { get; set; }
        public string? UserName { get; set; }


    }
    public class VehicleGlobalDto
    {

        public DateTime FromDate { get; set; }
        public DateTime UpDate { get; set; }
        public int UpDay { get; set; }
        public int UpMonth { get; set; }
        public int UpYear { get; set; }
        public int FromDay { get; set; }
        public int? FromMonth { get; set; }
        public int FromYear { get; set; }
        public VehicleSourceType VehicleSourceType { get; set; }
        public InjunctionStatus? InjunctionStatus { get; set; }
        // public  int UserId { get; set; }
        public string? UserName { get; set; }



    }
}