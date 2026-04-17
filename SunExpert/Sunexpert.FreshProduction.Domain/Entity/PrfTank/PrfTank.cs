using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfTank
    {
        public int TnkID { get; set; }
        public int TypeTankID { get; set; }
        public byte TypeLineProcess { get; set; }
        public byte TypeDestiny { get; set; }
        public int TnkNumberTreatment { get; set; }
        public int TnkPosition { get; set; }
        public DateTime TnkHourEntry { get; set; }
        public DateTime TnkHourExit { get; set; }
        public DateTime? DateEndCooling { get; set; }
        public byte TnkState { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }

        public virtual List<PrfTankDetail> itemsDetail { get; set; }


        public decimal TemperatureBegin { get; set; }
        public decimal? TemperatureEnd { get; set; }
    }
}
