using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        List<TasListSuppliesCE> TasListSuplierSupervisor_search(int PlId, byte TypeCultive, string search);
        DataTableAdapter TasListSupplieDetail_P(DataTableRequest dt);
        void TasListSupplieDetail_Save(TasListSupplieDetail obj);
    }
}
