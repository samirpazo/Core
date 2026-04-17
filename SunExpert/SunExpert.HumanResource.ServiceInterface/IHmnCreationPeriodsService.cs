using System.Collections.Generic;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SunExpert.Helper.Plugin;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnCreationPeriods_P(DataTableRequest obj);
        HmnCreationPeriods HmnCreationPeriods_Save(HmnCreationPeriods obj);
        List<HmnCreationPeriods> HmnCreationPeriods_L(byte type, int? year);

    }
}
