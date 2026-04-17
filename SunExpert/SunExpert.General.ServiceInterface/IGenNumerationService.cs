using System.Collections.Generic;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        DataTableAdapter GenNumerationByPagination(DataTableRequest dt);
        List<GenGenericTypeCE> GenGenericTypeByTablesNoNumeration();
        GenNumeration GenNumerationInsert(GenNumeration num, int usrCreate);
        GenNumeration GenNumerationUpdate(GenNumeration num, int usrUpdate);

    }
}
