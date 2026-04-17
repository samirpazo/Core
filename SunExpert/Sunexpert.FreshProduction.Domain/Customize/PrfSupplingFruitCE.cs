using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class PrfSupplingFruitCE
    {
        public TimeSpan HORA { get; set; }
        public string CULTIVO { get; set; }
        public string VARIEDAD { get; set; }
        public string CALIBRE { get; set; }
        public int LOTE { get; set; }
        public int CANTIDADJABAS { get; set; }
        public DateTime FECHACOSECHA { get; set; }
        public DateTime FECHADECALIBRE { get; set; }
        public string ZONAPROCEDENCIA { get; set; }
        public string OBSERVACION { get; set; }
    }
}
