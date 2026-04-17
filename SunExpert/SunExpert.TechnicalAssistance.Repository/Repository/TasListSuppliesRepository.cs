using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public List<TasListSuppliesCE> TasListSuplierSupervisor_search(int PlID, byte TypeCultive, string search)
        {
            return _DbContext.TasListSuplierSupervisor_search(PlID, TypeCultive, search);
        }
        public DataTableAdapter TasListSupplieDetail_P(DataTableRequest dt)
        {
            {
                return _DbContext.TasListSupplieDetail_P(dt);
            }

        }
    }
}
