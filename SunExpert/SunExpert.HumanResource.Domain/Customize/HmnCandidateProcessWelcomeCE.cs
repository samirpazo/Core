using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnCandidateProcessWelcomeCE
    {
        public int CprID { get; set; }
        public int RprID { get; set; }
        public int PrsID { get; set; }
        public int PstID { get; set; }
        public int CurrentStageID { get; set; }
        public byte CprStatus { get; set; }
        public DateTime? CprStartDate { get; set; }
        public bool CprSendNotification { get; set; }

        public string FullName { get; set; }
        public string NtpName { get; set; }
        public string PositionName { get; set; }
        public string PemEmail { get; set; }

        public int ReqID { get; set; }
        public int AreID { get; set; }
        public string AreName { get; set; }
        public int? RecruitmentOwnerUsrID { get; set; }
    }
}
