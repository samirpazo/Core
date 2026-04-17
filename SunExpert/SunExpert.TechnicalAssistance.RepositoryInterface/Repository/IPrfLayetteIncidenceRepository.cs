using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        DataTableAdapter PrfLayetteIncidence_P(DataTableRequest dr);
    }

}