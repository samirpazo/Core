using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfLayettePositionCE
    {
        public int LypID { get; set; }
        public byte? TypeLayette { get; set; }
        public int? TypeLayetteID { get; set; }
        public string LypDescription { get; set; }
        public byte? LypPosition { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public virtual List<PrfLayetteDetailCE> children { get; set; }
        public int? LytID { get; set; }
    }
}
