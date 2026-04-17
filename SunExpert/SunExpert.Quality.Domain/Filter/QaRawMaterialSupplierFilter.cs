using System;

namespace SunExpert.Quality.Domain.Filter
{
    public class QaRawMaterialSupplierFilter
    {
        public string Search { get; set; }
        //public int? TypeCrop { get; set; }
        //public int? TypeCultive { get; set; }
        public int? CmaID { get; set; }
        public int? Status { get; set; }
        public DateTime? BeginStart { get; set; }
        public DateTime? BeginDate { get; set; }

    }
}
