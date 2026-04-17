using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnBusTurn
    {
        public int BtrID { get; set; }
        public int BscID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime? BtrDateBegin { get; set; }
        public DateTime? BtrDateEnd { get; set; }
    }
}
