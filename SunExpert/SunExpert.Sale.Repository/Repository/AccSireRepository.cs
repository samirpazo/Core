using System.Data;
using SunExpert.Sale.Domain.Filter;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        #region SIRE
        public DataTable AccSire_List(AccSireFilter fil)
        {
            return _DbContext.AccSire_List(fil);
        }
        #endregion
    }
}
