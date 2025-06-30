using System.ComponentModel.DataAnnotations;

namespace Models.Settings
{
    public class AccidentType
    {
        public int AccidentTypeId { get; set; }
        [Required]
        [Display(Name ="Accident Type")]
        public required string AccidentTypeName { get; set; } = null!;
        public int?  AccidentCauseId { get; set; } = null!;
    }
}
