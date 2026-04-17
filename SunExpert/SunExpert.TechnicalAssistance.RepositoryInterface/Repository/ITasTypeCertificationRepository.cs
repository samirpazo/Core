using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        #region TasSector
        DataTableAdapter TypeCertification_P(DataTableRequest dr);

        #endregion
    }
}

