using System;

namespace SunExpert.HumanResource.Domain.Filter
{
    public class HmnPreRegisterPersonFilter
    {
        public string PrsDocumentNumber { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }

    }
}
