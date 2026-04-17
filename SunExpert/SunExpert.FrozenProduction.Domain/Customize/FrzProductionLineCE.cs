using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProductionLineCE
    {
        public int LncID { get; set; }
        public int PdcID { get; set; }
        public string LncDescription { get; set; }
        public string TypeCultiveN { get; set; } // nombre del cultivo
        public int? TypeCultive { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        public string PdcDescription { get; set; }
        public int? LncState { get; set; }
        public int? CecID { get; set; }
        public string CecDescription { get; set; }

    }
}
