using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAdvanceProducerFarmLot
    {
        public int? ApfID { get; set; }
        public int AdpID { get; set; }
        public int FltID { get; set; }
        public int PrdID { get; set; }
        public int PrdCardCodeRc { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual TasAdvanceProducer AdvanceProducer { get; set; }

    }
}
