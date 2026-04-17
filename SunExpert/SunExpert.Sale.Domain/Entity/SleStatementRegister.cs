using System;
using System.Collections.Generic;

namespace SunExpert.Sale.Domain.Entity
{
    public class SleStatementRegister
    {
        public int StrID { get; set; }
        public string StrDescription { get; set; }
        public string StrSignature { get; set; }
        public string StrName { get; set; }
        public DateTime? StrDate { get; set; }
        public int? NtpID { get; set; }
        public int? StrAdditives { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual List<SleStatement> itemsDetail { get; set; }
    }
}
