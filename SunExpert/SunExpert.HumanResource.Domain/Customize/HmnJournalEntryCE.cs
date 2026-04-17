using System;
using System.Collections.Generic;

namespace SunExpert.HumanResource.Domain
{
    public class HmnJournalEntryCE
    {
        public int JdtNum { get; set; }
        public DateTime ReferenceDate { get; set; }
        public string Memo { get; set; }
        public string Reference { get; set; }
        public string Reference2 { get; set; }
        public string TransactionCode { get; set; }
        public string ProjectCode { get; set; }
        // public DateTime TaxDate { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Difference { get => Debit - Credit; }
        public string Indicator { get; set; }
        public string UseAutoStorno { get; set; }
        public DateTime StornoDate { get; set; }
        public DateTime VatDate { get; set; }
        public int Series { get; set; }
        public string Origen { get; set; }
        public int? TransID { get; set; }
        public byte JdtStatus { get; set; }
        public byte SecStatus { get; set; }
        public string sessionID { get; set; }
        public List<HmnJournalEntryDetailCE> HmnJournalEntriesDetail { get; set; }
    }
}
