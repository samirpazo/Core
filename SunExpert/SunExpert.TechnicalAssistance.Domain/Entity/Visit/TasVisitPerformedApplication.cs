using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Entity.Visit
{
    public class TasVisitPerformedApplication
    {
        public virtual List<TasVisitProductApplication> TasVisitProductApplications { get; set; }
        public virtual TasVisit TasVisit { get; set; }
        public int PapID { get; set; }
        public int VstID { get; set; }
        public decimal PapLiterWater { get; set; }
        public DateTime PapDate { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeFocused { get; set; }
        public byte? TypeApplication { get; set; }
        public DateTime PapDateEnd { get; set; }
        public decimal PapFuelExpense { get; set; }
        public Guid? UUID { get; set; }


        //TasVisitPerformedApplication()
        //{
        //    //CREA CON FECHA ACTUAL
        //    SecUpdate = DateTime.Now;
        //}
    }
}
