using System;

namespace SunExpert.InformationTechnology.Domain.Entity
{
    public class TicComponent
    {
        public int CptID { get; set; }
        public byte TypeComponent { get; set; }
        public byte TypeBrand { get; set; }
        public string CptModel { get; set; }
        public string CptSerie { get; set; }
        public byte? TypeColor { get; set; }
        public decimal? CptSppedy { get; set; }
        public decimal? CptMemory { get; set; }
        public string CptCapacity { get; set; }
        public string CptCapacity2 { get; set; }
        public string CptVersion { get; set; }
        public string CptController { get; set; }
        public string CptObservation { get; set; }
        public string CptQuantity { get; set; }
        public byte? TypeAcquisition { get; set; }
        public DateTime? DateAcquisition { get; set; }

        public byte CptStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrUpdateID { get; set; }
        public int UsrCreateID { get; set; }

    }
}
