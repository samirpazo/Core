using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfAlbaranFilter
    {

        public byte? TypeCultive { get; set; }
        public int RcfID { get; set; }
        public int CtgID { get; set; }

        public int? AlbStatusSap { get; set; }


        // Filter by Paginated
        public int? FltID { get; set; } //Lote ID
        public byte? TypeProcessingPlant { get; set; }
        public byte? TypeCrop { get; set; }
        public int? VrtID { get; set; }
        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }
        public int All { get; set; }
    }
}
