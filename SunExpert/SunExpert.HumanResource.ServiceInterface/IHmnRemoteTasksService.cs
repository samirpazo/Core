using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnRemoteTasks_P(DataTableRequest dtr);
        HmnRemoteTasks HmnRemoteTasks_S(HmnRemoteTasks obj);
        List<HmnRemoteTasksCE> HmnRemoteTasks_L(HmnRemoteTasksCE obj);
    }
}
