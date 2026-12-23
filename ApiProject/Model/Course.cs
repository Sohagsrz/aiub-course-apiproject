using System.ComponentModel.DataAnnotations;

namespace ApiProject.Model
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string? Title { get; set; }

        [Range(0, double.MaxValue)]
        public double Fee { get; set; }

        public DateOnly StartingDate { get; set; }

        [Range(1, int.MaxValue)]
        public int SeatCapacity { get; set; }
         

    }
}
