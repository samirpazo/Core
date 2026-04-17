using System;
using System.Collections.Generic;

namespace SunExpert.Management.Domain
{
    public class MngInstructionCE
    {
        public int InsID { get; set; }
        public int? InsTypeCapacitor { get; set; }
        public int? InsSite { get; set; }
        public int? InsTotalTime { get; set; }
        public byte? InsStatus { get; set; }
        public string InsObservation { get; set; }
        public string InsStatusName { get; set; }
        public string InsCenterCost { get; set; }
        public string AreName { get; set; }
        public int? InsAreSpeaker { get; set; }
        public DateTime InsDate { get; set; }
        public DateTime? IasDate { get; set; }
        public byte? TypeInstruction { get; set; }
        public int? CmpID { get; set; }
        public string CmpName { get; set; }
        public string TypeInstructionText { get; set; }
        public byte? SecStatus { get; set; }

        public List<MngInstructionInstructorCE> InstructionInstructor { get; set; }
        public int? IinID { get; set; }
        public int? IsbID { get; set; }
        public string IsbSubject { get; set; }
        public List<MngInstructionAttendanceCE> InstructionAttendance { get; set; }
        public int? IasID { get; set; }

        public int? TableID { get; set; }
        public string NtpFullName { get; set; }
        public string PrsDocumentNumber { get; set; }
        public byte? CtrStatus { get; set; }
        public int? AreID { get; set; }
        public string AreAbbreviation { get; set; }
        public DateTime InsDateEnd { get; set; }
        public string IinNamePerson { get; set; }
        public string IinDocumentNumber { get; set; }
        public string itemAnexo1 { get; set; }
        public string itemAnexo2 { get; set; }
        public string itemAnexo3 { get; set; }

        public byte? TypeModality { get; set; }
        public byte? TypeCost { get; set; }
        public decimal? AmountCost { get; set; }
        public byte? TypeProtocol { get; set; }
        public byte? TypeGerency { get; set; }
        public byte? TypeCurrency { get; set; }
    }
}
