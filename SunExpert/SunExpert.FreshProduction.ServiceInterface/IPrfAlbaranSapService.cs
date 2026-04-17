using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        bool LoadSAPAlbaranSap(SecUserSAPCE userSAP, PrfAlbaranSapLotCE alb);
        Task<bool> LoadSAPAlbaranServiceLayer(SecUserSAPCE userSAP, PrfAlbaranSapLotCE alb);
        DataTableAdapter PrfAlbaranSap_P(DataTableRequest dr);
        PrfAlbaranSap PrfAlbaranSap_I(PrfAlbaranSap obj);
        PrfAlbaranSapCE PrfAlbaranSap_S(PrfAlbaranFilter obj);
        List<PrfAlbaranCaliberSapCE> PrfAlbaranCaliberSap_S(PrfAlbaranFilter obj);
        PrfAlbaranSap PrfAlbaranSapAnulate_U(PrfAlbaranSap obj);
        DataTable PrfAlbaranSap_R(DataTableRequest dr);
        PrfAlbaranSapCE PrfAlbaranSap_verifSap(PrfAlbaranSap obj);
    }
}
