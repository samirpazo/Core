namespace SunExpert.Security.Domain
{
    using System;

    public partial class SecServiceControl
    {
        public SecServiceControl()
        {
        }

        public int SrvID { get; set; }
        public string SrvName { get; set; }
        public DateTime SrvDate { get; set; }
        public string SrvObservation { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
