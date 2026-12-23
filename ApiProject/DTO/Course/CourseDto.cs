namespace ApiProject.DTO.Course
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public double Fee { get; set; }
        public DateOnly StartingDate { get; set; }
        public int SeatCapacity { get; set; }
    }
}
