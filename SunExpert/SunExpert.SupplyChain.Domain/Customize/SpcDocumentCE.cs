using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.SupplyChain.Domain
{
    public class SpcDocumentCE
    {
        public int SpcdID { get; set; }
        public int SpcID { get; set; }
        public byte SpcType { get; set; }
        public string SpcTypeName { get; set; }
        public string SpcFilename { get; set; }
        public DateTime? SpcStartDate { get; set; }
        public DateTime? SpcExpireDate { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
