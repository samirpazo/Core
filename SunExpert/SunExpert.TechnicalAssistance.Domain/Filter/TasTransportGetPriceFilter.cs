using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTransportGetPriceFilter
    {
        public int? LocalityID { get; set; }
        public int? TypeTransport { get; set; }
        public DateTime? ScheduleDate { get; set; }
        public int? ZoneID { get; set; }
        public string ZoneName { get; set; }
        public int? ZoneKM { get; set; }
        public int? Javas { get; set; }
        public string PlateID { get; set; }
        public string PlateVehicle { get; set; }
        public int? TypeVehicleBrand { get; set; }
        public int? TypeCultive { get; set; }
        public string Crop { get; set; }
        public string Packer { get; set; }
        public int? CapMin { get; set; }
        public int? CapMax { get; set; }
    }
}
