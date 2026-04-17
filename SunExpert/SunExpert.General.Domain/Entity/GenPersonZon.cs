namespace SunExpert.General.Domain.Entity
{
    public class GenPersonZon
    {
        /*PrzID	PrzDescription	PrzStatus
         * SecStatus	
         * UsrCreateID	
         * SecCreate	
         * UsrUpdateID	
         * SecUpdate*/
        public int PrzID { get; set; }
        public string PrzDescription { get; set; }
        public byte? PrzStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
    }
}
