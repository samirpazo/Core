using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        #region TasSubSector
        public DataTableAdapter TasSubSector_P(DataTableRequest obj)
        {
            return _DbContext.TasSubSectorByPagination(obj);
        }
        public List<TasSubSector> SubSector_List(int StrID)
        {
            return _DbContext.SubSector_List(StrID);
        }
        #endregion
    }
}
