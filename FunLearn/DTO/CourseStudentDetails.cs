using FunLearn.Models;

namespace FunLearn.DTO
{
    public class CourseStudentDetails
    {
        public Course Course { get; set; }
        public User Parent { get; set; }
        public User Student { get; set; }
        public StudentCourse Regstation { get; set; }
    }
}
