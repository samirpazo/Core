using System;

namespace SunExpert.Management.Domain.Customize
{
    public class MngParkingPermitVehiclesCE
    {
        public int PkvID { get; set; }
        public int? PkpID { get; set; }
        public string LicensePlate { get; set; }
        public int? TypeBrand { get; set; }
        public byte? PropertyCard { get; set; }
        public byte? Soat { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TypeBrandDescription { get; set; }
    }
}
