using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzCreateTableCE
    {
        public int CttID { get; set; }
        public string CttName { get; set; }
        public byte? CttCapacity { get; set; }
        public byte? CttPosition { get; set; }
        public int? CttStatus { get; set; }
        public string sStatus { get; set; }
        public int? CecID { get; set; }

        public int? LncID { get; set; }
        public string LncDescription { get; set; }
        public string PdcDescription { get; set; }
        public string LineDescriptionName { get; set; }
        public int? CttInUse { get; set; }


        public int SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }

        public int? PdcID { get; set; }
        public string DedDescription { get; set; }
        public string CecDescription { get; set; }
        public int? typeCultive { get; set; }
    }
}
