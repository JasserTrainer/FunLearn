using FunLearn.Models;

namespace FunLearn.DTO
{
    public class StudentCourseContentDTO
    {
        public Content Content { get; set; }
        public ContentType ContentType { get; set; }
        public StudentContent StudentContent { get; set; }
    }
}
