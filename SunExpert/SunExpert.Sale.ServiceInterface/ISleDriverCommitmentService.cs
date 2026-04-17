using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain.Entity;

namespace SunExpert.Sale.ServiceInterface
{
    public partial interface ISaleService
    {
        DataTableAdapter SleDriverCommitment_P(DataTableRequest dtr);

        SleDriverCommitment SleDriverCommitment_S(SleDriverCommitment obj);
    }
}
