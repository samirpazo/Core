using System.Collections.Generic;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        #region TasSector
        DataTableAdapter TasSector_P(DataTableRequest dr);
        List<TasSector> Sector_List(string Search);
        #endregion
    }
}
