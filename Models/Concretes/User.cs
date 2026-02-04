using LoginAndRegister.Models.Abstracts;

namespace LoginAndRegister.Models.Concretes
{
    public class User : BaseEntity
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }

        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}
