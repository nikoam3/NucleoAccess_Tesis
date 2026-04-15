using System;


namespace NucleoAccess.Data.Models
{
    public class UsersZonesAccess
    {
        public string UserId { get; set; }
        public int ZoneId { get; set; }
        public DateTime AccessStartDate { get; set; }
        public DateTime? AccessEndDate { get; set; }
    }
}
