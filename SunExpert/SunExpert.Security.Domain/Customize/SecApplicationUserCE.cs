using System;
using System.Collections.Generic;
using SunExpert.Security.Domain.Customize;

namespace SunExpert.Security.Domain
{
    public class SecApplicationUserCE
    {
        public int? UsrID { get; set; }
        public string UsrName { get; set; }
        public string UsrPassword { get; set; }
        public byte? UsrPasswordChange { get; set; }
        public int? NtpID { get; set; }
        public byte? UsrStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? AreID { get; set; }
        public int? CtrID { get; set; }
        public int? TypeLogin { get; set; }
        public DateTime? SecUpdate { get; set; }
        public List<SecAlertCE> Alerts { get; set; }
        public string CardCode { get; set; }
        public Guid UUID { get; set; }
        public string SignatureBase64 { get; set; }

        public string Token { get; set; }
    }
}
