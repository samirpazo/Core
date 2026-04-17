namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasReceptionStorageDetail
    {

        public int RsdID { get; set; }
        public int RseID { get; set; }
        public int PsdID { get; set; }
        public int RsdQuantityReceived { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }


        public int VrtID { get; set; }
        public byte TypeLocation { get; set; }
        public int FltID { get; set; }

        public virtual TasReceptionStorage TasReceptionStorage { get; set; }
    }
}
