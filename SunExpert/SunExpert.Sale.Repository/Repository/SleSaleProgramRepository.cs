using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public DataTableAdapter SleSaleProgram_P(DataTableRequest dtr)
        {
            return _DbContext.SleSaleProgram_P(dtr);
        }


        public List<SleSaleProgramCE> SleSaleProgram_L(int SpgWeek)
        {
            return _DbContext.SleSaleProgram_L(SpgWeek);
        }
    }
}
