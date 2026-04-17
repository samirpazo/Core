using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasFarmLotPlantsCE
    {
        public int FlpID { get; set; }
        public int FltID { get; set; }
        public int FltPlants { get; set; }
        public string FltSowingYear { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }

    }
}
