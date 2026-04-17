namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnEntryPersonBus
    {
        public int EpbID { get; set; }
        public int BtrID { get; set; }
        public string EpbDocumentNumber { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public string EpbLatitude { get; set; }
        public string EpbLongitude { get; set; }
    }
}
