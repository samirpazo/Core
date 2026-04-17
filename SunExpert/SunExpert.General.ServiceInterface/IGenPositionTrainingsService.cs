using System.Collections.Generic;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;


namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        DataTableAdapter GenPositionTrainings_P(DataTableRequest dtr);
        GenPositionTrainings GenPositionTrainings_S(GenPositionTrainings obj);
    }
}
