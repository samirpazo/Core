using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfOrdersProjection
    {
        [Key]
        public int OrpID { get; set; }
        public int PrdID { get; set; }
	    public int QuantityJabas { get; set; }
        public byte CaliberOrder { get; set; }
        public byte StatusCertificate { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        //public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        //public DateTime? SecUpdate { get; set; }
    }
}
