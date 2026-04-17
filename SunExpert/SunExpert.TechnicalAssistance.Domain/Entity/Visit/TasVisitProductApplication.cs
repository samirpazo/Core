using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity.Visit
{
    public class TasVisitProductApplication
    {
        public virtual TasVisitPerformedApplication TasVisitPerformedApplication { get; set; }
        public int PpaID { get; set; }
        public int PapID { get; set; }

        public string PpaObservation { get; set; }
        public byte TypeUnit { get; set; }
        public int? LsID { get; set; }
        public decimal PpaDose { get; set; }
        public decimal AmountTotal { get; set; }
        public byte TypeAplication { get; set; }

        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; } = DateTime.Now;
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public Guid? UUID { get; set; }
    }
}
