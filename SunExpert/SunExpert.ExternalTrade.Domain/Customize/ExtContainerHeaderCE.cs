using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtContainerHeaderCE
    {
        public int DepartureWeek { get; set; }
        public int ArrivalWeek { get; set; }
        public string ShippingLine { get; set; }
        public string Vessel { get; set; }
        public string Container { get; set; }
        public string ETD { get; set; }   // viene como VARCHAR(10)
        public string ETA { get; set; }   // viene como VARCHAR(10)
        public int TotalContainers { get; set; }
    }
}
