using System;

namespace SunExpert.SupplyChain.Domain
{
    public class SpcTrafficViolationCE
    {
        public int TrvID { get; set; }
        public string Code { get; set; }
        public int NtpID { get; set; } //GenNaturalPersonDriver 
        public int VehID { get; set; } //MngVehicle - TasAssitementDriverVehicle
        public int SpcID { get; set; }
        public int? CmaID { get; set; }
        public int? ViolationLevel { get; set; }
        public int ViolationType { get; set; } // Definition('Leve', 'Grave', 'Muy Grave')
        public string Description { get; set; } // Detalle de la infracción
        public string Location { get; set; }
        public DateTime ViolationDate { get; set; }
        public string Inspector { get; set; }   // Nombre del inspector o policía que la registró
        public string Sanction { get; set; }    // Descripción de la sanción
        public decimal? Amount { get; set; }
        public int State { get; set; }  // Definition('Pendiente', 'Pagada', 'Apelada', 'Cancelada')
        public string Observations { get; set; }    // Notas adicionales
        public string EvidencePhoto { get; set; }
        public string DocumentPdf { get; set; }
        public string ViolationLevelText { get; set; }
        public string ViolationTypeText { get; set; }
        public string StateText { get; set; }
        public string CmaName { get; set; }

        public string SpcDocument { get; set; }
        public string SpcCompanyName { get; set; }
        public string TypeVehicleText { get; set; }
        public string TypeBrandText { get; set; }
        public string TypeColorText { get; set; }
        public string VehPlate { get; set; }
        public string AdvDriverDNI { get; set; }
        public string LicenseDriver { get; set; }
        public string DriverName { get; set; }



        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
