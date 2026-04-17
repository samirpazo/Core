using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingLinesCE
    {
        public int PklID { get; set; }
        public string PklDescription { get; set; }
        public string PklDescriptionExit { get; set; }
        public int? PklStatus { get; set; }
        public int? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrID { get; set; }
        public int? UsrUpdate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? CecID { get; set; }
        public string CecDescription { get; set; }
        public byte? PklByp { get; set; }
    }
}
