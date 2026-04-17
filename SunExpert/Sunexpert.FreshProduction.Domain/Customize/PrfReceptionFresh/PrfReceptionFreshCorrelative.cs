using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFreshCorrelative
    {
        public int RcfID { get; set; } //PK
        public byte? TypeDestiny { get; set; }
        public byte? TypeProcessingPlant { get; set; }
        public byte? TypeCultive { get; set; }
    }
}
