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
        DataTableAdapter HmnMassiveAssistanceGang_P(DataTableRequest dt);
        List<HmnMarking> HmnMassiveAssistanceGang_S(List<HmnMarking> obj);
        List<HmnMassiveAssistanceGangCE> HmnMassiveAssistanceGang_L(HmnMassiveAssistanceGangCE obj);
    }
}
