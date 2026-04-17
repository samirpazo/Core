using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfCoolingChamberBatchExcelCE
    {
        public DateTime Fecha_Inicio { get; set; }
        public DateTime Fecha_Fin { get; set; }
        public string Tunnel { get; set; }
        public int Cantidad_Pallets { get; set; }
        public string Pallets { get; set; }
    }
}
