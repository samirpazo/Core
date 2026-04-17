using System;

namespace SunExpert.HumanResource.Domain.Filter
{
    public class HmnMarkingFilter
    {
        public DateTime? MrkDateEntry { get; set; }
        public DateTime? MrkDateExit { get; set; }
        public int? CmpID { get; set; }
        public int? TypePayroll { get; set; }
        public int? AreID { get; set; }
        public int? GngID { get; set; }
        public int? TypeTurn { get; set; }
        public string PrsDocumentNumber { get; set; }
        public int? WkrID { get; set; }
        public int? UsrUpdateID { get; set; }
    }
}
