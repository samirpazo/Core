using System;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class MenuDailyDetailCE
    {
        public int MddID { get; set; }
        public int MndID { get; set; }
        public byte? TypeContent { get; set; }
        public string TypeContentText { get; set; }
        public string MddDescription { get; set; }
        public byte SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
