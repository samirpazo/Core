using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity.Visit
{
    public class TasVisitStagePhenological
    {
        public virtual TasVisit TasVisit { get; set; }
        public int StpID { set; get; }
        public byte TypeStatePhenological { set; get; }
        public decimal StpPercentage { set; get; }
        public int VstID { set; get; }
        public byte? SecStatus { set; get; }
        public DateTime SecCreate { set; get; }
        public DateTime? SecUpdate { set; get; }
        public int UsrCreateID { set; get; }
        public int? UsrUpdateID { set; get; }
        public Guid? UUID { get; set; }
        //TasVisitStagePhenological()
        //{
        //    //CREA CON FECHA ACTUAL
        //    SecUpdate = DateTime.Now;
        //}
    }
}
