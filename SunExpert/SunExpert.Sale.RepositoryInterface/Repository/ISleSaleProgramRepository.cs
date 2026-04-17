using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    public partial interface ISaleRepository
    {
        DataTableAdapter SleSaleProgram_P(DataTableRequest dtr);

        List<SleSaleProgramCE> SleSaleProgram_L(int SpgWeek);
    }
}
