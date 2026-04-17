using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfCreatePalletTempCE
    {
        public int CptID { get; set; }
        public byte TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int NumberGirdle { get; set; }
        public byte CptState { get; set; }
        public DateTime? CptDateSend { get; set; }
        public int PrsID { get; set; }
        public Byte IsRework { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int LppQuantityJaba { get; set; }

        public string RcfID { get; set; }
        public string TypeCertificationName { get; set; }

        public int? PtmID { get; set; }
    }
}
