using System;
using System.Collections.Generic;

namespace SunExpert.DinningHall.Domain.Entity
{
    public class MenuDaily
    {
        public int MndID { get; set; }
        public int MltID { get; set; }
        public int MntID { get; set; }
        public DateTime MndDate { get; set; }
        public int? MndReserve { get; set; }
        public int? MndReserveConfirmate { get; set; }
        public int MndExtra { get; set; }
        public int MndExtraConfirmate { get; set; }
        public int? MndUnplanned { get; set; }
        public int? MndUnplannedConfirmate { get; set; }
        public byte MndStatus { get; set; }
        public string MndObservation { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual List<MenuDailyDetail> details { get; set; }
    }
}
