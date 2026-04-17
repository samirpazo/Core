using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitRecomendationCE
    {
        public int RcmID { get; set; }
        public int? PlID { get; set; }
        public string PlName { get; set; }
        public int? VstID { get; set; }
        public int? RchID { get; set; }
        public byte? TypeApplication { get; set; }
        public int? LsID { get; set; }
        public int? Line { get; set; }
        public string LsName { get; set; }
        public string LsDescription { get; set; }

        public decimal? RcmDose { get; set; }
        public byte? TypeUnit { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public string TypeApplicationName { get; set; }
        public string TypeUnitName { get; set; }

        //DATOS EXTRAS
        public byte? Rcmhandwashing { get; set; }
        public byte? RcmWithChairs { get; set; }
        public byte? RcmWithRoof { get; set; }
        public byte? RcmClosedAndLocked { get; set; }
        public byte? RcmWithEasels { get; set; }
        public int? RcmGatheringZoneNumber { get; set; }
        public byte? RcmOperative { get; set; }

        public byte? TypeOrder { get; set; }
        public DateTime? VstDate { get; set; }
        public string RchNote { get; set; }
        public int? CountProduct { get; set; }
        public string TypeOrderName { get; set; }
        public Guid? UUID { get; set; }

    }
}
