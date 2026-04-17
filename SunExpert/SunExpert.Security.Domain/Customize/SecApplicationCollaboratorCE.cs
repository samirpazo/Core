using System;
using System.Collections.Generic;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Domain
{
    public class SecApplicationCollaboratorCE
    {
        public int? ColID { get; set; }
        public string ColDNI { get; set; }
        public string ColPIN { get; set; }
        public byte? ColPINChange { get; set; }
        public int? NtpID { get; set; }
        public byte? ColStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? AreID { get; set; }
        public int? CtrID { get; set; }
        public int? TypeLogin { get; set; }
        public DateTime? SecUpdate { get; set; }
        public List<SecAlertCE> Alerts { get; set; } = new List<SecAlertCE>();

        public int StatusCollaborator { get; set; }

        // Propiedades adicionales para compatibilidad con el sistema existente
        public int? UsrID => ColID; // Alias para mantener compatibilidad
        public string UsrName => ColDNI; // Alias para mantener compatibilidad
        public string UsrPassword => ColPIN; // Alias para mantener compatibilidad
        public byte? UsrPasswordChange => ColPINChange; // Alias para mantener compatibilidad
        public byte? UsrStatus => ColStatus; // Alias para mantener compatibilidad
    }
}
