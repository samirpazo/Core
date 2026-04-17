using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        DataTableAdapter GenObjectAlias_P(DataTableRequest dt);
        GenObjectAlias GenObjectAlias_S(GenObjectAlias obj, int userID);
        GenObjectAlias GenObjectAlias_Get(int alsID);
        List<GenObjectAliasCE> GenObjectAlias_Tables(string search);
        List<GenObjectAliasCE> GenObjectAlias_Columns(string tableName, string search);
    }
}
