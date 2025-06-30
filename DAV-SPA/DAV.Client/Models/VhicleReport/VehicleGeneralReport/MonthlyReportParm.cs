namespace DAV.Client.Models.VhicleReport.VehicleGeneralReport
{
    public class MonthlyReportParm
    {
        public DateTime FromDate{ get; set; }
        public DateTime UpToDate{ get; set; }
        public int FromDay{ get; set; }
        public int FromMonth { get; set; }
        public int FromYear { get; set; }
         
        public int UpToDay{ get; set; }
        public int UpToMonth{ get; set; }
        public int UpToYear { get; set; }
        
    }
}
