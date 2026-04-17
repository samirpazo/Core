using System.Collections.Generic;

namespace SunExpert.General.Domain
{
    public partial class GenLevelApproval
    {
        public GenLevelApproval()
        {
            this.GenLevelApprovalPosition = new HashSet<GenLevelApprovalPosition>();
        }

        public int LvaID { get; set; }
        public byte TypeApprovalCircuit { get; set; }
        public byte LvaOrder { get; set; }
        public string LvaName { get; set; }
        public byte SecStatus { get; set; }
        public virtual ICollection<GenLevelApprovalPosition> GenLevelApprovalPosition { get; set; }

    }
}
