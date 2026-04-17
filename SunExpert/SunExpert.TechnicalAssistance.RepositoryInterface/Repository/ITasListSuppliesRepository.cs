using System.Collections.Generic;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        List<TasListSuppliesCE> TasListSuplierSupervisor_search(int PlId, byte TypeCultive, string search);
        DataTableAdapter TasListSupplieDetail_P(DataTableRequest dt);
    }
}
