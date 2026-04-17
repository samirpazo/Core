using System;

namespace SunExpert.General.Domain
{
    public class GenPropertySettings
    {
        public int ProID { get; set; }
        public int ObjectType { get; set; }
        public string ProName { get; set; }
        public string ProTableName { get; set; }
        public string ProDescription { get; set; }
        public byte TypeValue { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
