using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sunexpert.FreshProduction.Domain.Entity
{
    public class PrfSaveOrder
    {
        public int OrpID { get; set; }
        public int PrdID { get; set; }
        public int QuantityJabas { get; set; }
        public byte CaliberOrder { get; set; }
        public byte StatusCertificate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
