using FunLearn.Models;

namespace FunLearn.DTO
{
    public class CourseParentStudentDetails
    {
        public Course Course { get; set; }
        public User Parent { get; set; }
        public User Student { get; set; }
        public User Teacher { get; set; }
        public StudentCourse Regstation { get; set; }
    }
}
