using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnVacationsPrograming_P(DataTableRequest dtr);
        HmnVacationsPrograming HmnVacationsPrograming_S(HmnVacationsPrograming obj);
        HmnVacationsProgramingApproved HmnVacationsProgramingApproved_S(HmnVacationsProgramingApproved obj);
        HmnVacationsProgramingApprovedDetail HmnVacationsProgramingApprovedDetail_S(HmnVacationsProgramingApprovedDetail obj);
    }
}
