using SunExpert.Helper.Plugin;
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
        DataTableAdapter HmnDistributionControlWorker_P(DataTableRequest dt);
        HmnDistributionControlWorker HmnDistributionControlWorker_S(HmnDistributionControlWorker obj);

        HmnDistributionControlWorker HmnDistributionControlWorker_SM(List<HmnDistributionControlWorker> obj);
    }
}
