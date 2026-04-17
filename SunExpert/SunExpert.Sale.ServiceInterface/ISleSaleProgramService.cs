using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        DataTableAdapter SleSaleProgram_P(DataTableRequest dtr);

        List<SleSaleProgramCE> SleSaleProgram_L(int SpgWeek);

        SleSaleProgram SleSaleProgram_S(SleSaleProgram obj);

    }
}
