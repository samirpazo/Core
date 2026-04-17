namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnSchedulesDetail
    {
        public int SddID { get; set; }
        public int SdsID { get; set; }
        public byte? SddType { get; set; }
        public byte? SddDate { get; set; }
        public int SddMin { get; set; }
        public string SddHourBegin { get; set; }
        public string SddHourEnd { get; set; }
        public int UsrCreateID { get; set; }
        public byte? SecStatus { get; set; }

        public virtual HmnSchedules HmnSchedules { get; set; }
    }
}
