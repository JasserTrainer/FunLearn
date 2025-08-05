using FunLearn.Models;

namespace FunLearn.DTO
{
    public class CourseContentQuestionDTO
    {
        public Content Content { get; set; }
        public ContentType ContentType { get; set; }
        public Question Question { get; set; }  
    }
}
