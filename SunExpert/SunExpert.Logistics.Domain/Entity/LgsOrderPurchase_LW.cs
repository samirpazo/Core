using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsOrderPurchase_LW
    {
        public int UsrID { get; set; }
        public int NtpID { get; set; }
        public string UsrName { get; set; }
        public string NtpFullName { get; set; }
        public string NtpFullNameSupplier { get; set; }
        public int PrsID { get; set; }
        public string PpnNumberPhone { get; set; }
    }
}
