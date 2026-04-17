using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberPicking
    {
        public int ChpID { get; set; }
        public int CppID { get; set; }
        public string observations { get; set; }
        public DateTime SecCreate { get; set; }
        public int SecStatus { get; set; }
        public int QuantityBoxes { get; set; }
        public decimal QuantityBoxesWeight { get; set; }
        public int ChpStatus { get; set; }
        public int TypeCultive { get; set; }
        public int VrtID { get; set; }
        public int TypeCrop { get; set; }
        public int CumID { get; set; }
        public List<FrzChamberPickingDetail> pickingDetails { get; set; }
    }
}
