using System;
using System.Collections.Generic;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.RepositoryInterface.Repository
{
    public partial interface IHumanResourceRepository
    {
        int HmnCandidateInterviewResponse_Save(int CprID, string ResponsesJSON, int UsrID);
        List<HmnCandidateInterviewResponseCE> HmnCandidateInterviewResponse_ByCprID(int CprID);
    }
}
