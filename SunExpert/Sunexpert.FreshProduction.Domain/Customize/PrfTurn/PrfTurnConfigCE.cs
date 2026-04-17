namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTurnConfigCE
    {
        public int TcgID { get; set; }
        public byte? TypeShip { get; set; }
        public string TypeShipName { get; set; }
        public byte? TypeArea { get; set; }
        public string TypeAreaName { get; set; }
        public byte? TcgRequired { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
