using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzChamberDispatchTunnels
    {
        [Key]
        public int CdtID { get; set; }
        public string CdtDescripcion { get; set; }
        public int CdtStatus { get; set; }
        public int SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrID { get; set; }
        public int UsrUpdate { get; set; }
        public int CdtCapacity { get; set; }
        public int CdtCapacityTon { get; set; }
        public int CdtNumberColumn { get; set; }
        public int CdtLane { get; set; }
        public int CdtNumberSides { get; set; }
        public int CdtWarehouses { get; set; }



    }
}
