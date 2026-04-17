using System;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfTurnPresentation
    {

        public int TrpID { get; set; }
        public string TrpName { get; set; }
        public int TrnID { get; set; }
        public byte TypeArea { get; set; }
        public string ClnCode { get; set; }
        public byte TypeBoxPresentation { get; set; }
        public DateTime TrpDateBegin { get; set; }
        public DateTime TrpDateEnd { get; set; }
        public byte TrpStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public byte? TypeBrandBox { get; set; }

        public byte? TypeDestiny { get; set; }
        public byte? TypeCultive { get; set; }
        public int? VrtID { get; set; }
        public byte TypePresentationPacking { get; set; }
        public byte? TypeCrop { get; set; }
        public byte? TypeCaliber { get; set; }


    }
}
