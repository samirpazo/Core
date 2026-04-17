using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCustomersMaturationCE
    {
        public int CumId { get; set; }
        public string CumNombre { get; set; }
        public int CumCultivo { get; set; }
        public string TypeCultiveName { get; set; }
        public string CumCodigoSap { get; set; }
        public string TypeProcessMadName { get; set; } // nombre del estado
        public int CumState { get; set; }

        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
