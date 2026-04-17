using System;

namespace Sunexpert.FreshProduction.Domain
{
    public class PrfWeighedByBatchFilter
    {
        public int RcfID { get; set; }
        public int RcfGngID { get; set; }

        public byte TypeDoor { get; set; }
        public byte xPrint { get; set; }
        public DateTime? xDate { get; set; }
        public byte? TypeShip { get; set; }


    }
}
