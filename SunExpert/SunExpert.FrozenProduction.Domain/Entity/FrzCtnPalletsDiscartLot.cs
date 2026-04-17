namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzCtnPalletsDiscartLot
    {
        public int PdlID { get; set; }
        public int TypePallet { get; set; }
        public int PdlTypeDiscart { get; set; }
        // Variables predeterminadas
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
