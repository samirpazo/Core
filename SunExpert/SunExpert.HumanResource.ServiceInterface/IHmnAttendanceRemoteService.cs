using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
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
        DataTableAdapter HmnAttendanceRemote_P(DataTableRequest dtr);
        List<HmnRemoteWorkCE> HmnAttendanceRemote_List(HmnRemoteWorkCE obj);
        HmnAttendanceRemote HmnAttendanceRemote_S(HmnAttendanceRemote obj);
        List<HmnRemoteWorkCE> HmnAttendanceRemote_ListValidation(HmnRemoteWorkCE obj);
        List<HmnRemoteWorkCE> HmnAttendanceRemote_ListApproval(HmnRemoteWorkCE obj);
        List<HmnAttendanceRemoteCE> HmnAttendanceRemote_ListMarking(HmnAttendanceRemoteCE obj);
        List<HmnRemoteWorkCE> HmnAttendanceRemote_SeeValidations(HmnRemoteWorkCE obj);

    }
}
