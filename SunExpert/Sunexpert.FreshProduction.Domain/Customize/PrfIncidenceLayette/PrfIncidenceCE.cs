using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfIncidenceCE
    {
        public int LinID { get; set; }
        public int LytID { get; set; }
        public string LinReason { get; set; }
        public string LinDescription { get; set; }
        public DateTime LinStarTime { get; set; }
        public DateTime? LinEndTime { get; set; }
        public byte? TypeIncidence { get; set; }
        public string TypeIncidenceName { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public byte? TypeTurn { get; set; }
        public string TypeTurnName { get; set; }


        //Filtrado
        public DateTime? cDateInitial { get; set; }
        public DateTime? cDateFin { get; set; }

        //public int? LprID { get; set; }

        //public string DedDescription { get; set; }

        //public int? IncidenceID { get; set; }


        //// para listado de las canastillas
        //public int? LayID { get; set; }
        //public string Descripcion { get; set; }
    }
}
