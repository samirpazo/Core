using System;
using System.Runtime.Remoting.Messaging;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnCandidateProcessCE
    {
        public int CprID { get; set; }
        public int RprID { get; set; }
        public int PrsID { get; set; }
        public int PstID { get; set; }
        public int PstResponsibleID { get; set; }
        public int CurrentStageID { get; set; }
        public byte CprStatus { get; set; }
        public bool CprSendNotification { get; set; }
        public int SourceID { get; set; }
        public string FileKeyCV { get; set; }
        public string SourceDetail { get; set; }
        public int UsrCreateID { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }

        // Customized fields
        public string FullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public string PrsLastName { get; set; }
        public string PemEmail { get; set; }
        public string PpnNumberPhone { get; set; }
        public string PstName { get; set; }
        public string CurrentStageName { get; set; }
        public string CprStatusName { get; set; }
        public string SourceName { get; set; }
        public string UsrCreateName { get; set; }
        public string UsrUpdateName { get; set; }
    }
}
