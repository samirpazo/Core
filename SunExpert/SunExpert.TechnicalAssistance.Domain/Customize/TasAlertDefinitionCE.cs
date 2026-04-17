using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasAlertDefinitionCE
    {
        public int AldID { get; set; }
        public string AldName { get; set; }
        public int? FltID { get; set; }
        public string AldRelatedTable { get; set; }
        public string AldRelatedField { get; set; }
        public byte? TypeCondition { get; set; }
        public string DedDescription { get; set; }
        public string AldValue { get; set; }
        public string AldFormula { get; set; }
        public byte? SecStatus { get; set; }
    }
}
