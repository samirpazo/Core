using System.Collections.Generic;
using SunExpert.Sale.Domain.Customize;

namespace SunExpert.Sale.RepositoryInterface.Repository
{
    public partial interface ISaleRepository
    {
        List<SleSaleProgramDetailCE> SleSaleProgramDetail_L(int SpgID);
    }
}
