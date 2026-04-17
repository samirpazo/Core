using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfCoolingChamberFilter
    {
        public int ChaID { get; set; }
        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }
        public string TypeDestiny { get; set; }
        public byte InCamera { get; set; }

        public int PltID { get; set; }
        public string UwoCustomerID { get; set; }
        public int? PppPrePackingNumber { get; set; }
    }
}
