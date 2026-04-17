using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTechnicalVisitListEventCE
    {
        public int TvID { get; set; }
        public DateTime? TvDate { get; set; }
        public string TvSupervisorName { get; set; }
        public string TvObservation { get; set; }
        public byte TvStatus { get; set; }
        public string FagName { get; set; }
        public string FltName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string TypeVisitName { get; set; }
        public int? VstID { get; set; }
    }
}
