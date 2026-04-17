using System.Collections.Generic;
using System.Data;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        #region PROGRAMACION DE ACCESOS
        DataTableAdapter HmnAccessSchedulingPagination(DataTableRequest dt, HmnAccessSchedulingCE filter);
        int HmnAccessSchedulingSave(List<HmnAccessScheduling> obj, int usr);
        DataTable HmnAccessSchedulingReport(DataTableRequest dt, HmnAccessSchedulingCE obj);
        int HmnAccessSchedulingSaveEdit(HmnAccessScheduling obj, int usr);
        #endregion
    }
}
