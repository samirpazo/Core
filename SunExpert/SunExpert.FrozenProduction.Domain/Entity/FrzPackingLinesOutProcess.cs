using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzPackingLinesOutProcess
    {
        [Key]
        public int PlpID { get; set; }
        public int PloID { get; set; }
        public int PlpStatus { get; set; }
        public byte TypeTurn { get; set; }
        public byte TypeCultive { get; set; }
        public DateTime PlpdateProcess { get; set; }


        /* public byte SecStatus { get; set; }
         public int UsrCreateID { get; set; }
         public DateTime SecCreate { get; set; }
         public int UsrUpdateID { get; set; }
         public DateTime SecUpdate { get; set; }*/

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual List<FrzPackingResponsibleLinesDetail> FrzPackingResponsibleLinesDetail { get; set; }


    }
}
