using System.Collections.Generic;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        #region TasSubSector
        DataTableAdapter TasSubSector_P(DataTableRequest dr);
        List<TasSubSector> SubSector_List(int StrID);
        #endregion
    }
}
