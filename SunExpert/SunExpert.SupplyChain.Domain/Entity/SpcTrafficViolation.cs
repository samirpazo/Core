using System;

namespace SunExpert.SupplyChain.Domain.Entity
{
    public class SpcTrafficViolation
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


        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

    }
}
