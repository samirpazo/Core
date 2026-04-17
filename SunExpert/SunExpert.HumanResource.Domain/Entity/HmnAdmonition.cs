using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public partial class HmnAdmonition
    {
        public HmnAdmonition()
        {
            this.HmnAdmonitionDocument = new HashSet<HmnAdmonitionDocument>();
        }

        public int AdmID { get; set; }
        public byte TypeDocument { get; set; }
        public string AdmDocumentNumber { get; set; }
        public Nullable<int> WkrID { get; set; }
        public int NtpID { get; set; }
        public Nullable<int> CtmID { get; set; }
        public byte TypeAdmonition { get; set; }
        public string AdmObservation { get; set; }
        public string AdmReason { get; set; }
        public DateTime? AdmDate { get; set; }
        public DateTime? AdmDateStart { get; set; }
        public DateTime? AdmDateFinish { get; set; }
        public int UsrID { get; set; }
        public int PstUserID { get; set; }
        public byte SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte TypeLivelihood { get; set; }
        public byte? AdmStatus { get; set; }
        public virtual ICollection<HmnAdmonitionDocument> HmnAdmonitionDocument { get; set; }
    }
}
