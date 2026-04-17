using System;

namespace SunExpert.Management.Domain
{

    public partial class MngPhone
    {
        public int PhcID { get; set; }
        public string PhcNumber { get; set; }
        public System.DateTime PhcBuyDate { get; set; }
        public Nullable<System.DateTime> PhcCancelDate { get; set; }
        public byte TypeMobileOperator { get; set; }
        public byte PchStatus { get; set; }
        public int UsrID { get; set; }
        public byte SecStatus { get; set; }
        public System.DateTime SecDate { get; set; }
    }
}
