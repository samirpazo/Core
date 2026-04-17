using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzTonsInDayCE
    {
        public decimal? TotalTonelada { get; set; }
        public int? Dias { get; set; }
        public DateTime? FechaIngreso { get; set; }

        public string Color { get; set; }
    }
}
