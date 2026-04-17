using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnLinesProcess
    {
        public int ClpID { get; set; }
        public byte TypeCultive { get; set; }
        public int LncID { get; set; }
        public int PdcID { get; set; }
        // public int CecID { get; set; }
        public int ClpState { get; set; }
        //public int NtpID { get; set; }

        //Agregados c
        //  public byte? TypePresentation { get; set; }
        //  public byte? TypeCut { get; set; }
        //public int CumID { get; set; }
        //fin

        // public int? CotID { get; set; }
        // public string CotObservation { get; set; }


        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }


        public virtual List<FrzCtnLinesProcessResponsibleDetail> FrzCtnLinesProcessResponsibleDetail { get; set; }
    }
}
