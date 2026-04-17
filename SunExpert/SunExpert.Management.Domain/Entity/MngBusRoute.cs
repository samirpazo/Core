using System;

namespace SunExpert.Management.Domain.Entity
{
    public class MngBusRoute
    {
        public int RotID { get; set; }
        public int BscID { get; set; }
        public string RotAlias { get; set; }
        public DateTime RotStartDate { get; set; }
        public DateTime RotEndDate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string ReorderData { get; set; }

    }
}
