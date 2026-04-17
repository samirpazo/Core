namespace SunExpert.SAP.ServiceLayer.Models
{
    public class JournalEntries
    {
        public DateTime? ReferenceDate { get; set; }
        public DateTime? TaxDate { get; set; }
        public string? Memo { get; set; }
        public int? Series { get; set; }
        public List<JournalEntryLine>? JournalEntryLines { get; set; }
    }

    public class JournalEntryLine
    {
        public string? AccountCode { get; set; }
        public string? ShortName { get; set; }
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
        public string? LineMemo { get; set; }
        public string? Reference1 { get; set; }
        public string? Reference2 { get; set; }
        public string? CostingCode { get; set; }
        public string? CostingCode2 { get; set; }
        public string? CostingCode3 { get; set; }
        public string? U_SYP_TIPOCTA { get; set; }
    }
}
