namespace SunExpert.General.Domain.Entity
{
    public class GenWhatsApp
    {
        public int MgsID { get; set; }
        public string MsgNumberSender { get; set; }
        public string MsgNumberDestination { get; set; }
        public string MsgConfiguration { get; set; }
        public string MsgDescription { get; set; }
        public byte MsgEmitAlert { get; set; }
        public byte MsgQuantityAlert { get; set; }
        public string accountSid { get; set; }
        public string authToken { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
