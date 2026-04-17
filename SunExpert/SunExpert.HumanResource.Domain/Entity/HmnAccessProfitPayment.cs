using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnAccessProfitPayment
    {
        public int AcsID { get; set; }
        public string AppStand { get; set; }
        public byte? TypePayment { get; set; }
        public string AppPaycheck { get; set; }
        public string AppPayFile { get; set; }
        public DateTime AppDate { get; set; }
        public String AppDocumentNumber { get; set; }
        public byte? AppStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
