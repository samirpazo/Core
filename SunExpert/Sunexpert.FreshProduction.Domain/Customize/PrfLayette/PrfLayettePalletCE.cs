using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLayettePalletCE
    {
        public int LlpID { get; set; }
        public int LlpQuantityJaba { get; set; }
        public byte TypeDestiny { get; set; }
        public string TypeDestinyName { get; set; }
        public byte TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public string IsReworkName { get; set; }
        public int VrtID { get; set; }
        public string VrtName { get; set; }
        public string RcfID { get; set; }

        public virtual List<PrfLayetteParihuelaDetailCE> details { get; set; }


        public string ScfCode { get; set; }
        public string SecCreate { get; set; }
    }
}
