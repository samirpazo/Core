namespace SunExpert.Security.Domain
{
    public partial class SecRolOptionArea
    {
        public int RloID { get; set; }
        public int AreID { get; set; }
        public byte SecStatus { get; set; }

        public virtual SecRolOption SecRolOption { get; set; }
    }
}
