using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCtnDetailLinesProcessCE
    {

        public int DlpID { get; set; }
        public int PdgID { get; set; }
        public int ClpID { get; set; }
        public int CttID { get; set; }
        public byte DlpState { get; set; }
        public string PdgNameGroup { get; set; }
        public int numberPerson { get; set; }
        public string PdgNameGroupCut { get; set; }


        public DateTime? DlpHourInitialEstation { get; set; }
        public DateTime? DlpHourEndEstation { get; set; }
        public int? TrnID { get; set; }

        public int ClpState { get; set; }// ESTADO DE LA LINEA DE PRODUCCION


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
