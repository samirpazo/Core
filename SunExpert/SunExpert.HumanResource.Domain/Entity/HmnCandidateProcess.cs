using System;

namespace SunExpert.HumanResource.Domain.Entity
{
    public class HmnCandidateProcess
    {
        public int CprID { get; set; }
        public int RprID { get; set; }
        public int PrsID { get; set; }
        public int PstID { get; set; }
        public int CurrentStageID { get; set; }
        public byte CprStatus { get; set; }
        public int SourceID { get; set; }
        public string FileKeyCV { get; set; }
        public string SourceDetail { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
