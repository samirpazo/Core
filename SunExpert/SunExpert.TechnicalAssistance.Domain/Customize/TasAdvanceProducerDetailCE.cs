using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAdvanceProducerDetailCE
    {
        public int ApdID { get; set; }
        public int AdpID { get; set; }
        public int? LsID { get; set; }
        public byte? TypeProduct { get; set; }
        public string DedDescription { get; set; } //Descripcion Tipo Insumo
        public string LsDescription { get; set; } //Descripcion Insumo
        public string Description { get; set; } //Descripcion Insumo
        public int? TypeAdvance { get; set; }
        public string TypeAdvanceText { get; set; }
        public decimal Quantity { get; set; }
        public string DedUnit { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrCreateID { get; set; }

        public virtual TasAdvanceProducerCE AdvanceProducer { get; set; }
        public string ArtCode { get; set; }
        public string SubCategoryArticle { get; set; }
        public string UnitOfMeasuarement { get; set; }
        public decimal UnitPrice { get; set; }
        public string TypeCurrencyName { get; set; }
    }
}
