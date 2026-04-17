using System;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingWorkStation
    {
        [Key]
        public int PwsID { get; set; }
        public string PwsDescription { get; set; }
        public int SecStatus { get; set; }
        public int PwsStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrCreate { get; set; }
        public int UsrUpdate { get; set; }
        public DateTime SecUpdate { get; set; }

    }
}
