using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfChamberPositionCE
    {
        public int ChpID { get; set; }
        public int? ChaID { get; set; }
        public string ChpDescription { get; set; }
        public byte? ChpPosition { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public virtual List<PrfCoolingChamberCE> children { get; set; }
    }
}
