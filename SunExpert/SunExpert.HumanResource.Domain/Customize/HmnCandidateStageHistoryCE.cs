using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnCandidateStageHistoryCE
    {
        public int CshID { get; set; }
        public int CprID { get; set; }
        public int StageID { get; set; }
        public string StageName { get; set; }
        public int Status { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }

        // Customized fields
        public string StatusName { get; set; }
        public string UsrCreateName { get; set; }
    }
}
