using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Security.Domain.Customize
{
    public class SecApplicationCustomerCE
    {
        public int CusID { get; set; }
        public string CusName { get; set; }
        public string CusPassword { get; set; }
        public byte? CusPasswordChange { get; set; }
        public int? NtpID { get; set; }
        public byte? CusStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? AreID { get; set; }
        public int? CtrID { get; set; }
        public int? PstID { get; set; }
        public int? TypeLogin { get; set; }
        public List<SecAlertCE> Alerts { get; set; } = new List<SecAlertCE>();
        public int? StatusCustomer { get; set; }
        public string CardCode { get; set; }
    }
}
