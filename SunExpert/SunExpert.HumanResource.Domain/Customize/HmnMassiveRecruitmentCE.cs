using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnMassiveRecruitmentCE
    {
        public int MrcID { get; set; }
        public int CmpID { get; set; }
        public string MrcUUID { get; set; }
        public byte MrcStatus { get; set; }
        public string MrcDescription { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        // Customized fields
        public string CmpName { get; set; }
        public DateTime? CmpEndDate { get; set; }
        public bool IsActive { get; set; }
        public string MrcStatusName { get; set; }
        public string UsrCreateName { get; set; }
        public string UsrUpdateName { get; set; }

        // Counters
        public int TotalCandidates { get; set; }
        public int SelectedCount { get; set; }
    }
}
