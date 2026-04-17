using System;

namespace Sunexpert.FreshProduction.Domain.Entity.Maintenance
{
    public class MaintenanceZonLocation
    {
        public int ZliID { get; set; }
        public byte TypeZonLocation { get; set; }
        public byte ZliIgnore { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
