using System;

namespace SunExpert.General.Domain
{

    public partial class GenJuridicPerson
    {
        public GenJuridicPerson()
        {
            //this.MngInstructionAttendance = new HashSet<MngInstructionAttendance>();
            //this.MngInstructionInstructor = new HashSet<MngInstructionInstructor>();
        }

        public int JrpID { get; set; }
        public string JrpName { get; set; }
        public string JrpBusinessName { get; set; }
        public int PrsID { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrUpdateID { get; set; }
        public DateTime SecUpdate { get; set; }
        public virtual GenPerson GenPerson { get; set; }

        //    public virtual ICollection<MngInstructionAttendance> MngInstructionAttendance { get; set; }
        //    public virtual ICollection<MngInstructionInstructor> MngInstructionInstructor { get; set; }
    }
}
