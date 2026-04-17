using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasVisitArticle
    {
        public string AtvID { get; set; }
        public int TvID { get; set; }
        public decimal TvaQuantity { get; set; }
        public string Unit { get; set; }
        public int TvaID { get; set; }
        public byte? SecStatus { get; set; }
        public Guid? UUID { get; set; }
        public virtual TasTechnicalVisit TechnicalVisitC { get; set; }
    }
}
