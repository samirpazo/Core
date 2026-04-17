using System;

namespace SunExpert.Management.Domain.Entity
{
    public class MngPayment
    {
        public int PmtID { get; set; }
        public string PmtFile { get; set; }
        public int DocNum { get; set; }
        public string PmtParameter { get; set; }
        public string PmtMessage { get; set; }
        public int DocEntry { get; set; }

        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
