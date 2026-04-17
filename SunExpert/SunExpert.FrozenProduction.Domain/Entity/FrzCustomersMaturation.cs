namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCustomersMaturation
    {
        public int CumId { get; set; }
        public string CumNombre { get; set; }
        public int CumCultivo { get; set; }
        public string CumCodigoSap { get; set; }
        public int CumState { get; set; }

        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

    }
}
