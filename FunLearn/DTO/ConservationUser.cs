using FunLearn.Models;

namespace FunLearn.DTO
{
    public class ConservationUser
    {
        public Conservation Conservation { get; set; }
        public User User { get; set; }
        public Course Course { get; set; }
    }
}
