using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberPrePacking
    {
        public int CppID { get; set; }
        public int PapID { get; set; }
        public DateTime CppDateCreate { get; set; }
        public int CumID { get; set; }
        public int numberShipment { get; set; }
        public int versionnumber { get; set; }
        public int TypePacking { get; set; }
        public int TypeCultive { get; set; }
        public int TypeCrop { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrID { get; set; }
        public int TypeCut { get; set; }
        public string reasonChange { get; set; }
        public int SecStatus { get; set; }
        public virtual List<FrzChamberPrePackingDetail> ListPackingDetails { get; set; }
        public byte IsPicking { get; set; }
        public virtual List<FrzPrePackingTypesCultive> FrzTypesCultive { get; set; }
        public virtual List<FrzPrePackingTypesCut> FrzTypesCut { get; set; }
        public virtual List<FrzPrePackingTypesPacking> FrzTypesPacking { get; set; }
        public virtual List<FrzChamberPrePackingCustomers> ListClient { get; set; }
        public int CmaID { get; set; }
        public int NumberBox { get; set; }

    }
}
