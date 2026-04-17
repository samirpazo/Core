using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPrePackingTypesPacking
    {
        public int CtgID { get; set; }
        public int CppID { get; set; }
        public int DedValue { get; set; }
        public int CtpStatus { get; set; }
        public int SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreate { get; set; }
        public int UsrUpdate { get; set; }
        public FrzChamberPrePacking prePacking { get; set; }
    }
}
