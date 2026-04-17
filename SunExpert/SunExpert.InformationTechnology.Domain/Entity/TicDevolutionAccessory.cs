using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicDevolutionAccessory
    {
        public int TdaID { get; set; }
        public int EanID { get; set; }
        public int CgeID { get; set; }
        public int EayID { get; set; }
        public int? TdtDevolutionComplete { get; set; }
        public byte? TdtStatus { get; set; }
        public byte? TdtStatusDevolution { get; set; }
        public DateTime? TdtDateDevolution { get; set; }
        public DateTime? TdTDateReplacement { get; set; }
        public string TdtObservation { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

    }
}
