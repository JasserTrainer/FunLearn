using FunLearn.Models;

namespace FunLearn.DTO
{
    public class ChildCourseDTO
    {
        public Course Course { get; set; }
        public User Student { get; set; }
        public StudentCourse Regstation { get; set; }
    }
}
