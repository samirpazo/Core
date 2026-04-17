using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfTagPresentationSupervisorCE
    {
        public int? TpsID { get; set; }
        public int? TrpID { get; set; }
        public int? TpsAmount { get; set; }
        public int? TpsAmountPrint { get; set; }
        public int? TpsAmountPrintReal { get; set; }
        public byte? TypeBoxPresentation { get; set; }
        public string TypeBoxPresentationText { get; set; }
        public string TypeBoxPresentationHelper { get; set; }
        public string TypeCultiveText { get; set; }
        public string VrtDescription { get; set; }
        public string TypeDestinyText { get; set; }
        public string CustomerName { get; set; }
        public byte? TypePresentationPacking { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public string TypePresentationPackingColor { get; set; }
        public string TypePresentationPackingName { get; set; }
        public string TypeAreaName { get; set; }
        public byte? TypeArea { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TypeTurnPresentationName { get; set; }

        public virtual List<PrfTagPresentationSupervisorCountCE> itemsDetail { get; set; }
    }
}
