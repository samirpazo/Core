using System;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class SupplyingOfLots
    {
        public int SppID { get; set; }
        public int LlpID { get; set; }
        public int SppQuantityJaba { get; set; }
        public string RcfID { get; set; }
        public int LlpQuantityJaba { get; set; }
        public byte SecStatus { get; set; }
        public byte TypeDestiny { get; set; }
        public byte TypeLineProcess { get; set; }
        public byte SppState { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SppDate { get; set; }
        public string TypeCaliberName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeCultiveName { get; set; }
        public string VrtName { get; set; }
    }
}
