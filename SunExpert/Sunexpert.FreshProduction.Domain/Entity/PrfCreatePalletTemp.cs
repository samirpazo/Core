using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfCreatePalletTemp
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

    }
}
