using System;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzTemperatureHoursEthylene
    {
        public int TehID { get; set; }
        public decimal Temperature { get; set; }
        public decimal MaxTemperature { get; set; }
        public decimal MinTemperature { get; set; }
        public decimal HoursEthylene { get; set; }
        public decimal MaxHoursEthylene { get; set; }
        public decimal MinHoursEthylene { get; set; }
        public int? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public byte TypeStateFruit { get; set; }
        public byte TypeCultive { get; set; }
        public int? VrtID { get; set; }
    }
}
