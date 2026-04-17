using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace SunExpert.TechnicalAssistance.Domain.Entity.Visit
{
    public class TasVisitRecomendation
    {
        //TasVisitRecomendation()
        //{
        //    //CREA CON FECHA ACTUAL
        //    SecUpdate = DateTime.Now;
        //}

        public int RcmID { get; set; }
        public int PlID { get; set; }
        //public int VstID { get; set; }
        public byte? TypeApplication { get; set; }
        public int LsID { get; set; }
        public decimal RcmDose { get; set; }
        public byte TypeUnit { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public byte? TypeOrder { get; set; }
        public Guid? UUID { get; set; }

        //DATOS EXTRAS
        //public byte? Rcmhandwashing { get; set; }
        //public byte? RcmWithChairs { get; set; }
        //public byte? RcmWithRoof { get; set; }
        //public byte? RcmClosedAndLocked { get; set; }
        //public byte? RcmWithEasels { get; set; }
        //public int? RcmGatheringZoneNumber { get; set; }
        //public byte? RcmOperative { get; set; }


        public int RchID { get; set; }
        [ForeignKey("RchID")]
        public virtual TasVisitRecomendationHead VisitRecomendationHead { get; set; }


    }
}
