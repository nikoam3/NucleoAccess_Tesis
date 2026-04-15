using System;

namespace NucleoAccess.Data.Models
{
    public class UsersDTO
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Role { get; set; }
        public string CardRfidId { get; set; }
        public bool IsActive { get; set; }

        public DateTime? CertificationExpiration { get; set; }
    }
}
