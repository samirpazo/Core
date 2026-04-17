using System;
using System.Collections.Generic;

namespace SunExpert.Management.Domain
{

    public partial class MngInstruction
    {
        public MngInstruction()
        {
            this.MngInstructionAttendance = new HashSet<MngInstructionAttendance>();
            this.MngInstructionInstructor = new HashSet<MngInstructionInstructor>();
        }

        public int InsID { get; set; }
        public int? InsTypeCapacitor { get; set; }
        public int? InsSite { get; set; }
        public int InsTotalTime { get; set; }
        public byte? InsStatus { get; set; }
        public string InsObservation { get; set; }
        public string InsCenterCost { get; set; }
        public int? InsAreSpeaker { get; set; }
        public string itemAnexo1 { get; set; }
        public string itemAnexo2 { get; set; }
        public string itemAnexo3 { get; set; }
        public DateTime InsDate { get; set; }
        public byte TypeInstruction { get; set; }
        public int? CmpID { get; set; }
        public byte TypeModality { get; set; }
        public byte TypeCost { get; set; }
        public decimal AmountCost { get; set; }
        public byte TypeProtocol { get; set; }
        public byte TypeCurrency { get; set; }
        public byte TypeGerency { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public virtual ICollection<MngInstructionAttendance> MngInstructionAttendance { get; set; }
        //public virtual List<MngInstructionAttendance> MngInstructionAttendance { get; set; }

        public virtual ICollection<MngInstructionInstructor> MngInstructionInstructor { get; set; }
    }
}
