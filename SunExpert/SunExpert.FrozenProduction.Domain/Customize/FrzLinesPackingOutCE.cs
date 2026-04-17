using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzLinesPackingOutCE
    {
        public int PloID { get; set; }
        public string PloDescription { get; set; }
        public byte PloStatus { get; set; }



        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
