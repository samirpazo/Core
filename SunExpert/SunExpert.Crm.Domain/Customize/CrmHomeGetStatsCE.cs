using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Crm.Domain.Customize
{
    public class CrmHomeGetStatsCE
    {
        public string Title { get; set; }
        public int? Value { get; set; }
        public decimal? Variation { get; set; }
        public string Icon { get; set; }
        public byte? IsCurrency { get; set; }
    }
}
