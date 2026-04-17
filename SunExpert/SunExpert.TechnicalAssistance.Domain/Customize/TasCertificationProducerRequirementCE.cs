namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasCertificationProducerRequirementCE
    {
        public int CprID { get; set; }
        public int CpID { get; set; }
        public int CrqID { get; set; }
        public string CprObservation { get; set; }
        public byte CprMeets { get; set; }
        public byte SecStatus { get; set; }
        public string Requirement { get; set; }
    }
}
