using System;

namespace Sunexpert.FreshProduction.Domain.Customize
{
    public class TreatmentCE
    {
        public int TnkID { get; set; }
        public int TnkNumberTreatment { get; set; }
        public DateTime? TnkHourEntry { get; set; }
        public DateTime? TnkHourExit { get; set; }
        public DateTime? DateEndCooling { get; set; }
        public byte? TypeDestiny { get; set; }
        public int DetailCount { get; set; }
        public string Destino { get; set; }
        public string tiempo { get; set; }
    }
}
