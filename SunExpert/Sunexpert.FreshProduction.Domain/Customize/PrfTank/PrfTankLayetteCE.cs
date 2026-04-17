using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTankLayetteCE
    {
        public int LytID { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
        public int TypeLayetteNumber { get; set; }
        public byte TypeFrontLayyete { get; set; }
        public string TypeFrontLayyeteName { get; set; }
        public byte TypeTimeHidro { get; set; }
        public string TypeLayetteName { get; set; }
        public string TypeTimeHidroName { get; set; }
        public DateTime SecCreate { get; set; }
        public byte LytState { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
