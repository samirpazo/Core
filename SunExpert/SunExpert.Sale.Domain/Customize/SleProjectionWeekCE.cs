using System;

namespace SunExpert.Sale.Domain
{
    public class SleProjectionWeekCE
    {
        public int SpwID { get; set; }
        public byte? TypeCultive { get; set; }
        public byte? TypeCrop { get; set; }
        public DateTime? SpwDateBegin { get; set; }
        public DateTime? SpwDateEnd { get; set; }
        public int? VrtID { get; set; }
        public int? ZonID { get; set; }
        public int? SpwWeek { get; set; }
        public Decimal? SpwQuantity { get; set; }
        public int? TcID { get; set; }
        public decimal? SpwTotal { get; set; }
        public decimal? SpwContainer { get; set; }
        public decimal? SpwPallet { get; set; }
        public byte? SpwStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string DedDescription { get; set; }
        public string VrtDescription { get; set; }
        public string ZonDescription { get; set; }
        public string TcDescription { get; set; }
    }
}
