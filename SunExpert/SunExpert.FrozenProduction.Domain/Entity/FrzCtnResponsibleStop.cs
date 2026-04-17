using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnResponsibleStop
    {
        public int CrpID { get; set; }
        public string CrpDescription { get; set; }
        public byte CrpState { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual List<FrzCtnResponsibleStopDetail> FrzCtnResponsibleStopDetail { get; set; }
    }
}
