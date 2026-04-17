using System;

namespace SunExpert.General.Domain
{
    public partial class GenParameter
    {
        public int PrmID { get; set; }
        public string PrmName { get; set; }
        public string PrmDescription { get; set; }
        public byte TypeValue { get; set; }
        public string PrmValue { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
