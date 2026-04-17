using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasHarvestScheduleMaterial
    {
        //Subir 
        public int MtrId { get; set; }
        public int GfrID { get; set; }
        public int ArcID { get; set; }
        public string MtrMaterial { get; set; }
        public decimal? MtrQuantity { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        //public int? MtrUnit { get; set; }
        public virtual TasHarvestScheduleForeman TasHarvestScheduleForeman { get; set; }
    }
}
