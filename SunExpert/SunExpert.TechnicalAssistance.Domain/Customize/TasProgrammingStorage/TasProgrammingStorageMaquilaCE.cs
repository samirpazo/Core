using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasProgrammingStorageMaquilaCE
    {
        public int PseID { get; set; }
        public int PrdID { get; set; }
        public string PrdName { get; set; }
        public int? FagID { get; set; }
        public string FagName { get; set; }
        public int? FltID { get; set; }
        public string FltName { get; set; }
        public byte TypeDestiny { get; set; }
        public byte TypeOrigin { get; set; }
        public byte TypeLoad { get; set; }
        public string TypeDestinyName { get; set; }
        public byte TypeTransport { get; set; }
        public string TypeTransportName { get; set; }
        public string TypeServiceName { get; set; }
        public string TypeProcessingPlantName { get; set; }
        public string TypeBalerName { get; set; }
        public byte? TypeService { get; set; }
        public byte? TypeProcessingPlant { get; set; }
        public byte? TypeBaler { get; set; }
        public DateTime PseAproximateArrivaleDate { get; set; }
        public string TptEnrollment { get; set; }
        public string TptDriverName { get; set; }
        public byte TypeCharge { get; set; }
        public string TypeChargeName { get; set; }
        public byte SecStatus { get; set; }
        public byte PseState { get; set; }
        public byte? TypeEntryMerchandise { get; set; }
        public string NumDocDriver { get; set; }
        public string LicenseDriver { get; set; }
        public int? PseStatusGuide { get; set; } //para saber si ya se genero su guia
        public string TypeBrandName { get; set; }
        public string RegistrationConstancy { get; set; }
        public string VehRuc { get; set; }
        public string VehBusinessName { get; set; }
        public int? PseQuantityTotal { get; set; }
        public string IDLots { get; set; }
    }
}
