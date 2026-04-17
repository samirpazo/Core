using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnBusTurnCE
    {
        public int BtrID { get; set; }
        public int? BscID { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? Quantity { get; set; }
        public int? BscCapacity { get; set; }
        public string BscDniDriver { get; set; }
        public DateTime? BtrDateBegin { get; set; }
        public DateTime? BtrDateEnd { get; set; }
    }
}
