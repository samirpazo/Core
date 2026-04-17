using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLayetteFormedCE
    {

        public int LytID { get; set; }
        public byte? LytState { get; set; }

        public string RcfID { get; set; }

        public string TypeCultiveName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeFrontLayette { get; set; }
        public string TypeTimeHidro { get; set; }

        public string TypeLayetteName { get; set; }
        public string VrtName { get; set; }
        public int TnkID { get; set; }
        public int? TnkNumberTreatment { get; set; }
        public int? TnkPosition { get; set; }
        public DateTime? TnkHourEntry { get; set; }
        public DateTime? TnkHourExit { get; set; }
        public DateTime? TnkDate { get; set; }
        public DateTime? TnkDateReal { get; set; }
        public string TypeLineProcessName { get; set; }
        public string TypeTankName { get; set; }

        public string TypeCaliberName { get; set; }
        public int? LppQuantityJaba { get; set; }

        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
