namespace SunExpert.Api.Sunshine.Api.HumanResource.HumanResourceRequest
{
    public class SaveDetailScheduleRequest
    {
        public int SdsID { get; set; }
        public int SddType { get; set; }
        public int SddMin { get; set; }

        public string SddHourBegin { get; set; }
        public string SddHourEnd { get; set; }

        public int[] Days { get; set; } // Mejor que object[]
    }
}