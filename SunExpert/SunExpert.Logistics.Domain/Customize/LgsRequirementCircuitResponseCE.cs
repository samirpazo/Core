using SunExpert.Security.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Logistics.Domain.Customize
{
    public class LgsRequirementCircuitResponseCE
    {
        public LgsOrderPurchaseCE Order { get; set; }
        public List<SecApprovalCircuitCE> Circuits { get; set; }
    }
}
