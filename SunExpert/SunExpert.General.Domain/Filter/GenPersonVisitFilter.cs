using System;

namespace SunExpert.General.Domain.Filter
{
    public class GenPersonVisitFilter
    {
        public string PrvDocumentNumber { get; set; }
        public string PrvCompany { get; set; }
        public byte? TypeCompany { get; set; }
        public DateTime PrvBeginDate { get; set; }
        public DateTime PrvEndDate { get; set; }
        public DateTime PrvDateVisit { get; set; }
    }
}
