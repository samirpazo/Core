using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnDetailLinesProcess
    {
        public int DlpID { get; set; }
        public int PdgID { get; set; }
        public int ClpID { get; set; }
        public int CttID { get; set; }
        public byte DlpState { get; set; }
        public DateTime DlpHourInitialEstation { get; set; }
        public int TrnID { get; set; }

        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
