using System;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsWarehouseCE
    {
        public int WhsID { get; set; }
        public string WhsName { get; set; }
        public byte WhsCost { get; set; }
        public byte TypeWarehouse { get; set; }
        public string TypeWarehouseText { get; set; }
        public byte WhStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
