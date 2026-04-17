using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        List<HmnWorkerTabCE> HmnWokerTab_List(int PrsID);
    }
}
