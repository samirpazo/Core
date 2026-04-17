using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Domain
{
    public class HmnMedicalEvaluationFilter
    {
        public DateTime? MevDate { get; set; }
        public byte? MevStatus { get; set; }
    }
}
