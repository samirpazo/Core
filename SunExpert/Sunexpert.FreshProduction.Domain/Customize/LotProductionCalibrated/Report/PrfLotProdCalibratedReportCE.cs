
using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLotProdCalibratedReportCE
    {
        public int RcfID { get; set; }
        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }
        public int xFlag { get; set; }



        public virtual List<PrfLotProdCalibratedEventSelectionCE> itemsCalibratedEventSelection { get; set; }
        public virtual List<PrfLotProdCalibrateDiscardDamageLotCE> itemsDataDiscartDamageLot { get; set; }
        public virtual List<PrfLotProdCalibratedDiscardDamageDayCE> itemsDataDiscartDamageLotDay { get; set; }
        public virtual List<PrfLotProdCalibratedDaysCE> itemsCaliberDayOrigin { get; set; }
        public virtual List<PrfPercentCalibratedLotProducerCE> itemsPercentCalibratedLotProducer { get; set; }
        public virtual List<PrfPercentCalibratedProducerCE> itemsPercentCalibratedProducer { get; set; }




        //public virtual List<PrfLotProdCalibratedReportProducerCE> itemsProducer  { get; set; }
        //public virtual List<PrfLotProdCalibratedReportProducerOriginCE> itemsProducerOrigin { get; set; }
        //public virtual List<PrfLotProdCalibratedReportProducerVarietyCE> itemsProducerVariety { get; set; }
        //public virtual List<PrfLotProdCalibratedReportProducerTypeCropCE> itemsProducerTypeCrop { get; set; }

        //public virtual List<PrfLotProdCalibratedDiscartDamagePtjeCE> itemsDiscartDamagePtje { get; set; }
        //public virtual List<PrfLotProdCalibratedDiscartDamageCE> itemsDiscartDamage { get; set; }

        ////ultimo codigo 

        //public virtual List<PrfLotProdCalibratedDiscardDamageDayCE> itemsDataDiscartDamageLotDay { get; set; }
        //public virtual List<PrfLotProdCalibratedDiscardDamageWeeklyCE> itemsDataDiscartDamageWeekly { get; set; }
        //public virtual List<PrfLotProdCalibratedDaysCE> itemsCalibrateProducerDay { get; set; }
        //public virtual List<PrfLotProdCalibratedWeeklyCE> itemsCalibrateProducerWeekly { get; set; }

        //public virtual List<PrfPercentCalibratedLotProducerCE> itemsPercentCalibratedLotProducer { get; set; }
        //public virtual List<PrfPercentCalibratedProducerCE> itemsPercentCalibratedProducer { get; set; }





    }
}
