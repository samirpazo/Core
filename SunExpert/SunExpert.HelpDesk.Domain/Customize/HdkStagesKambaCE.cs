using System.Collections.Generic;

namespace SunExpert.HelpDesk.Domain.Customize
{
    public class HdkStagesKambaCE
    {
        public byte DedValue { get; set; }
        public int DefID { get; set; }
        public string DedDescription { get; set; }
        public string DedHelper { get; set; }
        public List<HdkTicketCE> child { get; set; }
    }
}
