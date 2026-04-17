using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfReceptionFreshOrdersCE
    {
        public int OrpID { get; set; }
        public int PrdID { get; set; }
        public string NameProducer { get; set; }
        public int QuantityJabas { get; set; }
        public byte CaliberOrder { get; set; }
        public byte StatusCertificate { get; set; }
        public DateTime SecCreate { get; set; }
    }
}
