using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzMaturationFloorPalletCE
    {
        public int PifID { get; set; }
        public int LlpID { get; set; }
        public DateTime PifDateBegin { get; set; }
        public DateTime PifDateEnd { get; set; }
        public int OriginID { get; set; }
        public string OriginName { get; set; }
    }
}
