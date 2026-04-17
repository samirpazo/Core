namespace SunExpert.Management.Domain
{
    public partial class MngMenuDailyDetail
    {
        public int MddID { get; set; }
        public int MndID { get; set; }
        public byte TypeMenuDetail { get; set; }
        public string MddDescription { get; set; }
        public byte SecStatus { get; set; }

        public virtual MngMenuDaily MngMenuDaily { get; set; }
    }
}
