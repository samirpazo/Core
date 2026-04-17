using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfPresentationConfigCE
    {
        public int? PrcID { get; set; }
        public string ClnCode { get; set; }
        public string CardName { get; set; }
        public byte? TypePresentationPacking { get; set; }
        public string TypePresentationPackingName { get; set; }
        public byte? TypeBoxPresentation { get; set; }
        public string TypeBoxPresentationName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCaliber { get; set; }
        public string TypeCaliberName { get; set; }
        public byte? TypeBrandBox { get; set; }
        public string TypeBrandBoxName { get; set; }
        public byte? TypeCrop { get; set; }
        public string TypeCropName { get; set; }
        public int VrtID { get; set; }
        public string VrtDescription { get; set; }

        public string PresentationName { get; set; }
        public byte? TypeExportRoute { get; set; }
        public string TypeExportRouteName { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
