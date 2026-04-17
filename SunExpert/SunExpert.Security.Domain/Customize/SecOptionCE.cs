namespace SunExpert.Security.Domain
{
    public partial class SecOptionCE
    {
        public SecOptionCE()
        {
        }

        public int OptID { get; set; }
        public byte TypeOption { get; set; }
        public string TypeOptionText { get; set; }
        public string OptCode { get; set; }
        public string OptName { get; set; }
        public string OptIcon { get; set; }
        public byte SecStatus { get; set; }
        public bool OptShowMobile { get; set; }
    }
}
