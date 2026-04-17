using System;
using System.Collections.Generic;

namespace SunExpert.Sale.Domain.Entity
{
    public class SleSaleProgram
    {
        public int SpgID { get; set; }
        public string SpgCustomerID { get; set; }
        public byte? TypeDestinity { get; set; }
        public byte? TypeCultive { get; set; }
        public int VrtID { get; set; }
        public decimal SpgTotal { get; set; }
        public DateTime? SpgDateBegin { get; set; }
        public DateTime? SpgDateEnd { get; set; }
        public int SpgWeek { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }

        public virtual List<SleSaleProgramDetail> SleSaleProgramDetails { get; set; }
    }
}
