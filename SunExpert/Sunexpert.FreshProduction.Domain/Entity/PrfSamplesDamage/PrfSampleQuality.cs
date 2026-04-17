using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfSampleQuality
    {
        public PrfSampleQuality()
        {
            this.SecUpdate = DateTime.Now;
        }
        public int SquID { get; set; }
        public int NtpIDForeman { get; set; }
        public decimal SquPercentage { get; set; }
        public decimal SquUnits { get; set; }
        public byte? UnitMeasurement { get; set; }
        public int RcfID { get; set; }
        public byte SquAwning { get; set; }
        public byte SquCleaning { get; set; }
        public string SquObservation { get; set; }
        public string SquCorrectiveActions { get; set; }

        public byte? TypeAlert { get; set; } //tipo de alerta

        public byte? SquStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //public byte SquVb { get; set; }

        public virtual List<PrfSampleQualityDetail> PrfSampleQualityDetail { get; set; }
        //public virtual List<PrfSampleQualityDamage> PrfSampleQualityDamage { get; set; }


        //   public string SquObservationBrix { get; set; }
    }
}
