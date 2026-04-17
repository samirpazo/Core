using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdCalibratedFilter
    {
        public int LpcID { get; set; }
        public byte? TypeDestiny { get; set; }
        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }

        public int CodeID { get; set; }
        public int PrsID { get; set; }
        public byte TypeCrop { get; set; }


        public byte ViewTotal { get; set; }
        public DateTime? cDateInitialCal { get; set; }
        public DateTime? cDateFinCal { get; set; }
        public DateTime? cDateInitialPack { get; set; }
        public DateTime? cDateFinPack { get; set; }
        public int? RcfID { get; set; }

        public int? TrnIDCal { get; set; }
        public int? TrnIDPack { get; set; }
        public string Search { get; set; }


        public byte? IsRework { get; set; }
        public int? TypeCerti { get; set; }

        public byte? IsFsma { get; set; }
        public int? VrtID { get; set; }
        public byte? Process { get; set; }


        public byte? ShowAll { get; set; }
        public byte? Hidro { get; set; }
        public byte? TypeBsnLine { get; set; }
    }
}
