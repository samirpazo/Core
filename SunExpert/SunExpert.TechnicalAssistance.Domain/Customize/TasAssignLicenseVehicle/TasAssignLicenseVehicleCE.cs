namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasAssignLicenseVehicleCE
    {
        public int cNum { get; set; }
        public int cAssignLicenseID { get; set; }
        public byte cTypeVehicleID { get; set; }
        public string cTypeVehicleName { get; set; }
        public byte cCategoryLicenseID { get; set; }
        public string cCategoryLicenseName { get; set; }
        public byte SecStatus { get; set; }
    }
}
