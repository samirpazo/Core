namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasAssistementDriverVehicleCE
    {
        public int AdvID { get; set; }
        public string AdvPlaqueVehicle { get; set; }
        public string AdvDriverDNI { get; set; }
        public string DriverName { get; set; }
        public int? NtpIDDriver { get; set; }
        public int VehID { get; set; }
        public byte? SecStatus { get; set; }
        //Para Listar en Programación de cosecha
        public byte TypeVehicle { get; set; }
        public string VehPlate { get; set; }
        public string TypeVehicleText { get; set; }
        public string Driver { get; set; }
        public string TypeBrandText { get; set; }
        public string TypeColorText { get; set; }
        public int? CfvCapacity { get; set; }
        public string NpdDocumentNumber { get; set; }
    }
}
