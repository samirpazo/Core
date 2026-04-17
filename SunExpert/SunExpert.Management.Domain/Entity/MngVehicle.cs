using System;

namespace SunExpert.Management.Domain
{
    public partial class MngVehicle
    {
        public int VehID { get; set; }
        public int AreID { get; set; }
        public byte? TypeArea { get; set; }
        public byte TypeVehicle { get; set; }
        public byte? TypeVehicleBrand { get; set; } //Canter / Fuso para AOperaciones A.
        public string VehPlate { get; set; }
        public string VehMotor { get; set; }
        public string VehSerie { get; set; }
        public byte TypeBrand { get; set; }
        public byte TypeModel { get; set; }
        public byte TypeColor { get; set; }
        public int VehFabricationYear { get; set; }
        public byte VehSeatCapacity { get; set; }
        public byte? TypeEnsuredr { get; set; }
        public DateTime? VehEnsuredInit { get; set; }
        public DateTime? VehEnsuredEnd { get; set; }
        public decimal? VehEnsuredCost { get; set; }
        public string VehPolicy { get; set; }
        public DateTime? VehPolicyInit { get; set; }
        public DateTime? VehPolicyEnd { get; set; }
        public DateTime? VehTechnicalReviewInit { get; set; }
        public DateTime? VehTechnicalReviewEnd { get; set; }
        public byte? TypeGpsProvider { get; set; }
        public string VehGpsNumber { get; set; }
        public DateTime? VehGpsInit { get; set; }
        public DateTime? VehGpsEnd { get; set; }
        public decimal VehMileage { get; set; }
        public byte VehStatus { get; set; }
        public string VehBusinessName { get; set; }
        public string VehRuc { get; set; }
        public int SpcID { get; set; } // Leyner
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string RegistrationConstancy { get; set; }
    }
}
