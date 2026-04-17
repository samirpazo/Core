using System.Data;
using SunExpert.Sale.Domain.Filter;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        #region SIRE
        DataTable AccSire_List(AccSireFilter fil);
        #endregion
    }
}
