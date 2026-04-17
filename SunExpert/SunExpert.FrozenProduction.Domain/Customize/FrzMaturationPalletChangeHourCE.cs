using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzMaturationPalletChangeHourCE
    { //TimeSpan hour, int id,string type
        public int Id { get; set; }
        public DateTime Hour { get; set; }
        public string Type { get; set; }

        public DateTime DateChange { get; set; }
    }
}
