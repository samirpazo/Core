namespace SunExpert.Management.Domain.Customize
{
    public class MngMonitoringBusCE
    {
        public int BscID { get; set; }
        public byte TypeDeparture { get; set; }
        public string TypeDepartureName { get; set; }
        public string BscLicencePlate { get; set; }
        public string BscCompany { get; set; }
        public string BscDniDriver { get; set; }
        public string BscNameDriver { get; set; }
        public int? BscCapacity { get; set; }
        public byte? TypeRoute { get; set; }
        public string TypeRouteName { get; set; }
        public byte? TypeDoor { get; set; }
        public string TypeDoorName { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? SecStatus { get; set; }
        public decimal? BscCost { get; set; }
        public string BscLicense { get; set; }
        public string BscSoat { get; set; }
        public string BscPropertyCard { get; set; }
        public string BscTechnicalReview { get; set; }
    }
}
