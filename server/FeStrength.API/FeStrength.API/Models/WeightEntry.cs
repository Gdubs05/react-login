using System.ComponentModel.DataAnnotations;

namespace FeStrength.API.Models

{
    public class WeightEntry
    {
        public int Id { get; set; }
        [Required]
        [Range(1, double.MaxValue)]
        public decimal Weight { get; set; }

        [Range(0, 100)]
        public decimal BodyFat { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }
}
