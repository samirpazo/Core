using System;
using System.Collections.Generic;

namespace SunExpert.Management.Domain
{
    public partial class MngInstructionSubject
    {
        public MngInstructionSubject()
        {
            this.MngInstructionInstructor = new HashSet<MngInstructionInstructor>();
        }

        public int IsbID { get; set; }
        public string IsbSubject { get; set; }
        public string IsbDescription { get; set; }
        public int? IsbDuration { get; set; }
        public int AreID { get; set; }
        public byte TypeInstruction { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual ICollection<MngInstructionInstructor> MngInstructionInstructor { get; set; }
    }
}
