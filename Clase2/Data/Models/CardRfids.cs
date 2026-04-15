using System;

namespace NucleoAccess.Data.Models
{
    public class CardRfids
    {
        public string CardRfidId { get; set; }
        public bool InUse { get; set; }
        public DateTime? CertificationExpiration { get; set; }
    }
}
