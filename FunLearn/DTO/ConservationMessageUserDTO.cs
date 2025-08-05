using FunLearn.Models;

namespace FunLearn.DTO
{
    public class ConservationMessageUserDTO
    {
        public Conservation Conservation { get; set; }
        public User User { get; set; }
        public Course Course { get; set; }

        public Message Message { get; set; }
    }
}
