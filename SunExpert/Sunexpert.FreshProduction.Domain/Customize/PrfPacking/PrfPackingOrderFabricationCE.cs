using System.Collections.Generic;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfPackingOrderFabricationCE
    {

        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string NormaReparto { get; set; }
        public double CntPlaneada { get; set; }

        public List<PrfPackingOrderFabricationDetailCE> itemsDetail { get; set; }
    }
}
