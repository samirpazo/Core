using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzTypeExitCategoryCE
    {
        public int CecID { get; set; }
        public string CecDescription { get; set; }
        public string PdcDescription { get; set; }
        //public int PdcID { get; set; }
        public int TypeFreezing { get; set; }
        public byte CecState { get; set; }
        public string CecColor { get; set; }

        public string TypeFreezingName { get; set; }
        public byte typeCultive { get; set; }
        public string typeCultiveN { get; set; }


        public string NameExit_Cultivo { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
