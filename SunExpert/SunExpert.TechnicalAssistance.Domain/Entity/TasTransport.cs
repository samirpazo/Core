using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasTransport
    {
        //Subir
        public int TptId { get; set; }
        public int HvsID { get; set; }
        public string TptEnrollment { get; set; }
        public string TptVehicle { get; set; }
        public string TptDriver { get; set; }
        public string TptTon { get; set; }
        public byte TypeLoad { get; set; }
        //public int? GfrId { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual TasHarvestSchedule TasHarvestSchedule { get; set; }
    }
}
