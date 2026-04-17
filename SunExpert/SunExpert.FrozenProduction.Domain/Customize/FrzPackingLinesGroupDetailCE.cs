using System.Collections.Generic;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzPackingLinesGroupDetailCE
    {
        public int PlpID { get; set; }
        public virtual List<FrzPackingLinesGroup> FrzPackingLinesGroup { get; set; }
    }
}
