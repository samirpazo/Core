namespace SunExpert.HumanResource.Domain
{
    public partial class HmnPersonWorkExperience
    {
        public int PweID { get; set; }
        public int NtpID { get; set; }
        public string PweCompany { get; set; }
        public string PweActivities { get; set; }
        public string PweYearActivities { get; set; }
        public byte SecStatus { get; set; }
    }
}
