using System;

namespace SunExpert.Management.Domain
{
    public class MngVehicleCE
    {
        public int? VehID { get; set; }
        public int? TypeArea { get; set; }
        public byte? TypeVehicle { get; set; }
        public string VehPlate { get; set; }
        public string VehMotor { get; set; }
        public string VehSerie { get; set; }
        public byte? TypeBrand { get; set; }
        public byte? TypeModel { get; set; }
        public byte? TypeColor { get; set; }
        public int? VehFabricationYear { get; set; }
        public byte? VehSeatCapacity { get; set; }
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
        public decimal? VehMileage { get; set; }
        public byte? VehStatus { get; set; }
        public byte? SecStatus { get; set; }
        public string TypeVehicleText { get; set; }
        public string TypeBrandText { get; set; }
        public string TypeModelText { get; set; }
        public string TypeColorText { get; set; }
        public string TypeEnsuredrText { get; set; }
        public string TypeGpsProviderText { get; set; }
        public string VehRuc { get; set; }
        public string VehBusinessName { get; set; }
        public string VehStatusText { get; set; }
        public byte? TypeVehicleBrand { get; set; }
        public string TypeVehicleBrandName { get; set; }
        public string RegistrationConstancy { get; set; }
        public string TypeVehicleNameDef { get; set; }

        public int? SpcID { get; set; } //Leyner
        public string SpcDocument { get; set; } //Leyner
        public string SpcCompanyName { get; set; } //Leyner
        public string searchText { get; set; } //Leyner
    }
}
