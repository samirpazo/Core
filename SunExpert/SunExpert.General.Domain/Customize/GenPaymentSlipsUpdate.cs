using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenPaymentSlipsUpdate
    {
        public int PspID { get; set; }
        public byte PspReceived { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? DeviceType { get; set; }
        public string Brand { get; set; }
        public string DeviceName { get; set; }
        public string ModelName { get; set; }
        public string OsName { get; set; }
        public string OsVersion { get; set; }
    }
}
