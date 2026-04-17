using System;

namespace SunExpert.HumanResource.Domain
{
    public class HmnJournalEntryDetailCE
    {
        public int JdtNum { get; set; }
        public int LineID { get; set; }
        public string AccountCode { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal FCDebit { get; set; }
        public decimal FCCredit { get; set; }
        public string FCCurrency { get; set; }
        public DateTime DueDate { get; set; }
        public string ShortName { get; set; }
        public string OcrCode1 { get; set; }
        public string OcrCode2 { get; set; }
        public string OcrCode3 { get; set; }
        public string Ref2 { get; set; }
    }
}
