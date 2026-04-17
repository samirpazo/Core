using System.Collections.Generic;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.Repository
{
    public partial class SaleRepository
    {
        public List<SleSaleProgramDetailCE> SleSaleProgramDetail_L(int SpgID)
        {
            return _DbContext.SleSaleProgramDetail_L(SpgID);
        }
    }
}
