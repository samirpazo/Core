using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnCandidateStageHistory
    {
        public int CshID { get; set; }
        public int CprID { get; set; }
        public int StageID { get; set; }
        public string StageName { get; set; }
        public int Status { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
    }
}
