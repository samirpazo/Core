using System.Data;
using SunExpert.Sale.Domain.Filter;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    public partial interface ISaleRepository
    {
        #region SIRE
        DataTable AccSire_List(AccSireFilter fil);
        #endregion
    }
}
