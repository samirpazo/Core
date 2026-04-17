using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.ServiceInterface
{
    public partial interface IGeneralService
    {
        GenPurchase GenPurchase_Save(GenPurchase obj, int UsrID);
        DataTableAdapter GenPurchase_P(DataTableRequest dr);
    }
}
