

namespace DAV.Client.Models.Settings
{
   public class Kebele //: Auditable
    {
        public int KebeleId { get; set; }
		public int WeredaId { get; set; }

		public string? KebeleCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }

    }
}
