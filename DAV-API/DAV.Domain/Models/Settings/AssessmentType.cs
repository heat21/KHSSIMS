using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using DAV.Domain.Models.Assessment;

public class AssessmentType
{
    public int AssessmentTypeId { get; set; }

    [Required]
    public required string Name { get; set; }  // e.g., "Quiz", "Midterm", "Final"

    [Range(0, 100)]
    public double MaxScore { get; set; }       // e.g., 10, 30, 60

    [Range(0, 100)]
    public double Weight { get; set; }         // e.g., 10%, 30%, 60% of final grade

   public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
}

