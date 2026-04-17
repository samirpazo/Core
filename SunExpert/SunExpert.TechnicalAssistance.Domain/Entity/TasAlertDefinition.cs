using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Domain.Entity
{
    public class TasAlertDefinition
    {
        public int AldID { get; set; }
        public string AldName { get; set; }
        public string AldRelatedTable { get; set; }
        public string AldRelatedField { get; set; }
        public int? FltID { get; set; }
        public byte? TypeCondition { get; set; }
        public string AldValue { get; set; }
        public string AldFormula { get; set; }
        public string AldFormulaSql { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
    }
}
