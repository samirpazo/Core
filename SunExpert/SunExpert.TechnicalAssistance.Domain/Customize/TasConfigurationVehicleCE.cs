using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasConfigurationVehicleCE
    {
        public int? CfvID { get; set; }
        //public string AdvPlaqueVehicle { get; set; }
        //public int? CfvCat { get; set; }
        //public string DedDescription { get; set; }
        public int? CfvCapacity { get; set; }
        public int? CfvCapacityMin { get; set; }
        public int? ArcID { get; set; }
        public string ArcDescription { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public string VehPlate { get; set; }
        public int? VehID { get; set; }
        public string VehSerie { get; set; }
        public string VehMotor { get; set; }
        public int? VehFabricationYear { get; set; }
        public byte? SecStatus { get; set; }

        //public byte DedValue { get; set; }
    }
}
