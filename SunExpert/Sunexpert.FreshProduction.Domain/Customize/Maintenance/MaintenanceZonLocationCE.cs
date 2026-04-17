using System;

namespace Sunexpert.FreshProduction.Domain.Customize.Maintenance
{
    public class MaintenanceZonLocationCE
    {
        public int ZliID { get; set; }
        public byte? TypeZonLocation { get; set; }
        public byte? ZliIgnore { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }
        public string ZonLocationDescription { get; set; }
        public string SecCreateString { get; set; }
    }
}
