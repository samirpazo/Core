using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Customize
{
    public class TltStatusTrelloCE
    {
        public int StrID { get; set; }
        public byte TypeStage { get; set; }
        public string StrName { get; set; }
        public virtual List<TltTaskCE> child { get; set; }
    }
}
