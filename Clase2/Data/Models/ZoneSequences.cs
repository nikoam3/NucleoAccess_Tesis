using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NucleoAccess.Data.Models
{
    public class ZoneSequences
    {
        public int SequenceId { get; set; }
        public int FromZoneId { get; set; }
        public int ToZoneId { get; set; }
        public bool IsRequired { get; set; }
    }
}
