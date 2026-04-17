using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using System.Data;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        List<HmnGenerateTxtCE> HmnGenerateTxt_L(HmnGenerateTxtCE filter);

        #region HmnGenerateTxt - Reporte
        DataTable HmnGenerateTxt_R(DataTableRequest dr);
        #endregion
    }
}
