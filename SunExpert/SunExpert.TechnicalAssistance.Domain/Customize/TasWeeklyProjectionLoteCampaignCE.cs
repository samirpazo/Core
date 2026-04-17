using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasWeeklyProjectionLoteCampaignCE
    {
        public string typeStatePhenologicalName { get; set; }
        public decimal StpPercentage { get; set; }
        public string DateBeginharvest { get; set; }
        public string DateEndharvest { get; set; }
        public int WptProjectedJabas { get; set; }

    }
}
