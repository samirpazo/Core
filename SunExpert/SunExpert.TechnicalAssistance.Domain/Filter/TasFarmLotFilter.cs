using System;

namespace SunExpert.TechnicalAssistance.Domain.Filter
{
    public class TasFarmLotFilter
    {
        public Decimal OriginTransfer { get; set; }
        public int? TypeSupplier { get; set; }
        public int? TypeCrop { get; set; }
        public int? Cultive { get; set; }
        public int? VrtID { get; set; }
    }
}
