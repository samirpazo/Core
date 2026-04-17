using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasMaterialM
    {
        public string MtrID { get; set; }
        public string MtrDescription { get; set; }
        public int MtrCategoriaID { get; set; }
        public int SecStatus { get; set; }
        public int UnidMeasureID { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateId { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
