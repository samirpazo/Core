using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasSector
        public DataTableAdapter TasSector_P(DataTableRequest obj)
        {
            return _DbContext.TasSectorByPagination(obj);
        }
        public List<TasSector> Sector_List(string Search)
        {
            return _DbContext.Sector_List(Search);
        }
        #endregion
    }
}
