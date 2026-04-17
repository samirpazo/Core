using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnDangerSSTDataCE
    {
        public int DgsID { get; set; }
        public int AreID { get; set; }
        public int PstID { get; set; }
        public byte SecStatus { get; set; }
        public List<HmnDangerSSTDetailCE> DangerSSTDetail { get; set; }
        public List<HmnDangerSSTRecommendation> DangerSSTRecommendation { get; set; }
    }
}
