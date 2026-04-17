using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasReceptionTransferCE
    {
        public int TrtID { get; set; }
        public int HvsID { get; set; }
        public int VehID { get; set; }
        public int? TransferQuantity { get; set; }
        public int? FrmID { get; set; }
        public string ForemanDNI { get; set; }
        public string ForemanName { get; set; }
        public string TypeVehicleName { get; set; }
        public string VehPlate { get; set; }
        public int? CfvCapacity { get; set; }
        public int? CapacityMin { get; set; }
        public int? CapacityMax { get; set; }
        public int? TrtDriverID { get; set; }
        public string TrtDriverDNI { get; set; }
        public string TrtDriverName { get; set; }
        public string TypeBrandName { get; set; }
        public string TypeColorName { get; set; }
        public string ArcName { get; set; }
        public string UploadFile { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? TransferDate { get; set; }
    }
}
