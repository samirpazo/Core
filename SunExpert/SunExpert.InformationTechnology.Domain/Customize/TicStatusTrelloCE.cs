using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicStatusTrelloCE
    {
        public int StrID { get; set; }
        public byte TypeStage { get; set; }
        public string StrName { get; set; }
        public virtual List<TicTaskCE> child { get; set; }
    }
}
