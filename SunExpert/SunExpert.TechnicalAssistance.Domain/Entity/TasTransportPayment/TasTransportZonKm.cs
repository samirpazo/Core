namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportZonKm
    {


        public int TrzID { get; set; }
        public int ZonIDP { get; set; } //Id de Zona - Punto de Partida
        public int ZonIDL { get; set; } //Id de Zona - Punto de Llegada
        public int TrzDistance { get; set; } //Distancia en KM
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
