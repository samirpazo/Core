using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnDistributionControl_P(DataTableRequest dt);

        List<HmnWorketActiveCE> HmnDistributionControl_L(HmnDistributionControlFilter dt);

        HmnDistributionControl HmnDistributionControl_S(HmnDistributionControl obj);
    }
}

