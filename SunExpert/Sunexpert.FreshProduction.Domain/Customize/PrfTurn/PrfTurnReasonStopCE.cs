using System;

namespace Sunexpert.FreshProduction.Domain.Customize.PrfTurn
{
    public class PrfTurnReasonStopCE
    {
        public int RstID { get; set; }
        public byte? TypeShip { get; set; }
        public string TypeShipName { get; set; }
        public string RstDescription { get; set; }
        public string TypeAreaName { get; set; }
        public byte? TypeArea { get; set; }
        public byte? RstStatus { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
