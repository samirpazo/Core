using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        #region PROGRAMACION DE ACCESOS
        DataTableAdapter HmnAccessSchedulingPagination(DataTableRequest dt, HmnAccessSchedulingCE filter);
        int HmnAccessSchedulingSave(List<HmnAccessScheduling> obj, int usr);
        DataTable HmnAccessSchedulingReport(DataTableRequest dt, HmnAccessSchedulingCE obj);
        #endregion
    }
}
