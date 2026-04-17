using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Entity;
using System;
using System.Data;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        DataTableAdapter HmnHoliday_P(DataTableRequest dt);
        HmnHoliday HmnHoliday_S(HmnHoliday obj);
        //List<HmnPositionCE> HmnPosition_List(HmnPositionFilter obj);
        DataTable HmnHoliday_assign(DataTable wkrIDs,DateTime date,decimal HourQuantity, int requestID);
    }
}
