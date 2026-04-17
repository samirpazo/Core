using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitPerformedActivitiesCE
    {
        public int? PacID { get; set; }
        public DateTime? PacBeginDate { get; set; }
        public DateTime? PacEndDate { get; set; }
        public byte? TypeActivity { get; set; }
        public string TypeActivityName { get; set; }
        public int? Line { get; set; }
        public int? VstID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        //campos agregados
        public byte? TypeIrrigation { get; set; }
        public byte? TypeDetailIrrigation { get; set; }
        public decimal? PacFlowIrrigation { get; set; }
        public decimal? PacTimeIrrigation { get; set; }
        public decimal? PacFuelCost { get; set; }
        public int? PacNumberOfTrees { get; set; }
        public byte? TypeWeeding { get; set; }
        public int? PacAmountFuelGallons { get; set; }
        public byte? TypeTrap { get; set; }
        public int? PacNumberTrap { get; set; }

        public string TypeWeedingName { get; set; }
        public string TypeTrapName { get; set; }
        public string TypeIrrigationName { get; set; }
        public string TypeDetailIrrigationName { get; set; }
        public Guid? UUID { get; set; }
    }
}
