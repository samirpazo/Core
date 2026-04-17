namespace SunExpert.General.Domain
{
    public class GenPositionReportCE
    {
        public int RppID { get; set; }
        public int Number { get; set; }
        public string RppDescription { get; set; }
        public int? PstID { get; set; }
        public string PstFrequency { get; set; }
        public byte RppFrequency { get; set; }
        public string RppFrequencyName { get; set; }
        public string RppUsers { get; set; }
        public byte SecStatus { get; set; }
        public byte RppStatus { get; set; }
        public System.DateTime SecDate { get; set; }
        public int HasObservation { get; set; }
        public string RppStatusDescription { get; set; }
    }
}
