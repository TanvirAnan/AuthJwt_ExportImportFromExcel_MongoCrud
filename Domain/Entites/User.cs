using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entites
{
    public class User : BaseEntity<Guid>
    {
   
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public Email Email { get; set; } = null!;

        public string Password { get; set; } = null!;
    }
}
