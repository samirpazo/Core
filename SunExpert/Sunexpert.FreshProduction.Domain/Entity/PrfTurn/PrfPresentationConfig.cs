namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfPresentationConfig
    {
        public int PrcID { get; set; }
        public string ClnCode { get; set; }//--No se registra
        public string CardName { get; set; }//--No se registra
        public byte? TypePresentationPacking { get; set; }
        public byte? TypeBoxPresentation { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCaliber { get; set; }//--No se registra
        public byte? TypeBrandBox { get; set; }//--No se registra
        public byte? TypeCrop { get; set; }       
        public int VrtID { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public byte? TypeExportRoute { get; set; }
    }
}
