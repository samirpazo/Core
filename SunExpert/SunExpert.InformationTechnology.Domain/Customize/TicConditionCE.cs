using System;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicConditionCE
    {
        public int? TctID { get; set; }
        public string TctName { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? TkcID { get; set; }
        public int? TskID { get; set; }
    }
}
