using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzConfigTunnelStatusCE
    {
        public int CtsID { get; set; }
        public int CtsEstatus { get; set; }
        public string TypeProcessMadName { get; set; } // nombre del estado
        public string CtsGroupName { get; set; }
        public byte CtsGroup { get; set; }
        public string CtsProjectedDateName { get; set; }
        public byte CtsProjectedDate { get; set; }
        public string CtsTemperatureName { get; set; }
        public byte CtsTemperature { get; set; }
        public string CtsHoursEthyleneName { get; set; }
        public byte CtsHoursEthylene { get; set; }

        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
