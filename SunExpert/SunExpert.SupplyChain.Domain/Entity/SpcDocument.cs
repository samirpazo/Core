using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.SupplyChain.Domain.Entity
{
    public class SpcDocument
    {
        public int? SpcdID { get; set; }
        public int SpcID { get; set; }
        public byte SpcType { get; set; }
        public string SpcFilename { get; set; }
        public DateTime? SpcStartDate { get; set; }
        public DateTime? SpcExpireDate { get; set; }

        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
