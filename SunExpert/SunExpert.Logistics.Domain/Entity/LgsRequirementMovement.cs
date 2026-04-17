using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Entity
{
    public class LgsRequirementMovement
    {
        public int MovID { get; set; }
        public int DerID { get; set; }
        public int? ReqID { get; set; }
        public int? OddID { get; set; }
        public string ArtCode { get; set; }
        public DateTime MovDate { get; set; }
        public byte MovType { get; set; }
        public decimal? QuantityBefore { get; set; }
        public decimal? QuantityChange { get; set; }
        public decimal? QuantityAfter { get; set; }
        public string WhsID { get; set; }

        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
