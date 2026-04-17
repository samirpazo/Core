using System.Collections.Generic;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        List<SleSaleProgramDetailCE> SleSaleProgramDetail_L(int SpgID);
    }
}
