using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.ExternalTrade.Domain.Customize
{
    public class ExtContainerDetailCE
    {
        public string Container { get; set; }
        public string Sizes { get; set; }
        public string Location { get; set; }
        public string TypeOfCrop { get; set; }
        public string Variety { get; set; }
        public int PL { get; set; }
        public int TotalPallet { get; set; }
    }
}
