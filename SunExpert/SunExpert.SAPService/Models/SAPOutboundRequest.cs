using SunExpert.Logistics.Domain;
using SunExpert.Security.Domain;

namespace SunExpert.SAPService.Models
{
    public class SAPOutboundRequest
    {
        public LgsRequirementCE Requirement { get; set; }
        public SecUserSAPCE UserSAP { get; set; }
    }
}
