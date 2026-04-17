using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTurnPresentationCE
    {
        public int TrpID { get; set; }
        public string TrpName { get; set; }
        public int? TrnID { get; set; }
        public byte? TypeBoxPresentation { get; set; }
        public byte? TypeArea { get; set; }
        public string ClnCode { get; set; }
        public string TypeBoxPresentationName { get; set; }
        public int TrpStop { get; set; }
        public DateTime? TrpDateBegin { get; set; }
        public DateTime? TrpDateEnd { get; set; }
        public byte? TrpStatus { get; set; }
        public string TrpStatusName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public byte? TypeCrop { get; set; }
        public byte? TypeCaliber { get; set; }



        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public string TypeDestinyName { get; set; }
        public byte? TypePresentationPacking { get; set; }
        public string TypePresentationPackingName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeBrandBoxName { get; set; }
        public string TypeTurnPresentationName { get; set; }
        public string TypeCaliberName { get; set; }

    }
}
