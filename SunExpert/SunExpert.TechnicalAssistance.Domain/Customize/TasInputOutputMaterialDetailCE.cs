using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasInputOutputMaterialDetailCE
    {
        public int IodID { get; set; }
        public int IomID { get; set; }
        public string ArtID { get; set; }
        public string ItemName { get; set; }
        public int IodCount { get; set; }
        public string IodColor { get; set; }
        public int IodEmpty { get; set; }
        public int IodFull { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
    }
}
