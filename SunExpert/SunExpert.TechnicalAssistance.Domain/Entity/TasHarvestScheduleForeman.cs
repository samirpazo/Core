using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasHarvestScheduleForeman
    {
        public int GfrID { get; set; }
        public int HvsID { get; set; }
        public int PrdID { get; set; }
        public int FltID { get; set; }
        public int GenForemanID { get; set; }
        public int HvsQuantityPerson { get; set; }
        public int HvsQuantityMaterial { get; set; }
        public int? NtpIDDriver { get; set; }
        public string DriverName { get; set; }
        public string VehPlate { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? NtpIDDriverSecondary { get; set; }
        public string VehPlateSecondary { get; set; }
        public virtual TasHarvestSchedule HarvestScheduleC { get; set; }
        public virtual List<TasHarvestScheduleMaterial> DetailsMaterial { get; set; }

    }
}
