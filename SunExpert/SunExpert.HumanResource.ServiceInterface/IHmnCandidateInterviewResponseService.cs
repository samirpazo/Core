using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        int HmnCandidateInterviewResponse_Save(int CprID, string ResponsesJSON, int UsrID);
        List<HmnCandidateInterviewResponseCE> HmnCandidateInterviewResponse_ByCprID(int CprID);
    }
}
