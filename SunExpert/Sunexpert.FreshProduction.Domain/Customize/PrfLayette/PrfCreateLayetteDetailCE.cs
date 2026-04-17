using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfCreateLayetteDetailCE
    {
        public int CldID { get; set; }
        public int LayID { get; set; }
        public int RcfID { get; set; }
        public byte TypeCaliber { get; set; }
        public byte TypeDestity { get; set; }
        public byte TypeCultive { get; set; }
        public byte TypeCrop { get; set; }
        public int VrtID { get; set; }
        public int LppQuantityJaba { get; set; }
        public byte CldStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        //GRILLA
        //public byte TypeCaliber { get; set; }
        public byte TypeDestiny { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypeDestinyName { get; set; }
        public string TypeCultiveName { get; set; }
    }
}
