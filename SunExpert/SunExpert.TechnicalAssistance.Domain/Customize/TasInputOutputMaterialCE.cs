using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasInputOutputMaterialCE
    {
        public int IomID { get; set; }
        public string CcmCode { get; set; }
        public int DrvID { get; set; }
        public string DriverName { get; set; }
        public string DocumentNumberDrv { get; set; }
        public int VehID { get; set; }
        public string Plate { get; set; }
        public int PrsID { get; set; }
        public string DocumentNumberPrs { get; set; }
        public string ResponsableName { get; set; }
        public DateTime IomDateCreate { get; set; }
        public string IomObservation { get; set; }
        public byte? IomStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
