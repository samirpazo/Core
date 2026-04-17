using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzExportPalletCustomerNumberOrderCE
    {
        public int? OrdID { get; set; } //Id de Pedido
        public string OrdName { get; set; }
        public string OrdAreProduction { get; set; }
        public string OrdCustomerID { get; set; }
        public DateTime? OrdDate { get; set; }
        public string OrdStatus { get; set; }
    }
}
