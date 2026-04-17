using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicComponentCE
    {
        public int CptID { get; set; }
        public byte TypeComponent { get; set; }
        public string TypeComponentName { get; set; }
        public byte TypeBrand { get; set; }
        public string TypeBrandName { get; set; }
        public string CptModel { get; set; }
        public string CptSerie { get; set; }
        public byte? TypeColor { get; set; }
        public string TypeColorName { get; set; }
        public decimal? CptSppedy { get; set; }
        public decimal? CptMemory { get; set; }
        public string CptCapacity { get; set; }
        public string CptCapacity2 { get; set; }
        public string CptVersion { get; set; }
        public string CptController { get; set; }
        public string CptObservation { get; set; }
        public int CptQuantity { get; set; }
        public string CptStatusName { get; set; }
        public string CptStatusColor { get; set; }
        public byte? TypeAcquisition { get; set; }
        public string TypeAcquisitionName { get; set; }
        public DateTime? DateAcquisition { get; set; }

        public string TypeAccessoryName { get; set; }
        public byte CptStatus { get; set; }
        public byte CptInUse { get; set; }
        public byte SecStatus { get; set; }
        public int UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
