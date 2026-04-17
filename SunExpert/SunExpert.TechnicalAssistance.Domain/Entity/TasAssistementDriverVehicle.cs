namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasAssistementDriverVehicle
    {
        public int AdvID { get; set; }
        public string AdvPlaqueVehicle { get; set; }
        public string AdvDriverDNI { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        //public DateTime SecCreate { get; set; }
        public byte SecStatus { get; set; }
    }
}
