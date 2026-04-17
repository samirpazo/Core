using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasConfigurationVehicle
    {
        public int CfvID { get; set; }
        public string VehPlate { get; set; }//CfvCat
        public int CfvCapacityMin { get; set; }
        public int CfvCapacity { get; set; }
        public int ArcID { get; set; }
        public int UsrCreateID { get; set; }
        //public DateTime SecCreate { get; set; }
        //public int UsrUpdateID { get; set; }
        //public DateTime SecUpdate { get; set; }
        public Byte SecStatus { get; set; }
    }
}
