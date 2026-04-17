using System;
using System.Collections.Generic;

namespace SunExpert.DinningHall.Domain.Customize
{
    public class MenuDailyCE
    {
        public int? MlrID { get; set; }
        public int MndID { get; set; }
        public int MltID { get; set; }
        public int MntID { get; set; }
        public DateTime MndDate { get; set; }
        public DateTime MndDateBegin { get; set; }
        public DateTime MndDateEnd { get; set; }
        public int? MndReserve { get; set; }
        public int? MndReserveConfirmate { get; set; }
        public int MndExtra { get; set; }
        public int MndExtraConfirmate { get; set; }
        public int? MndUnplanned { get; set; }
        public int? MndUnplannedConfirmate { get; set; }
        public byte MndStatus { get; set; }
        public string ContentText { get; set; }
        public string MenuTypeText { get; set; }
        public string MealTypeText { get; set; }
        public string MndObservation { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual List<MenuDailyDetailCE> details { get; set; }
        public int? UsrID { get; set; }
        public int? MrwRating { get; set; }
        public int? MrwID { get; set; }
        public string MrwComment { get; set; }
    }
}
