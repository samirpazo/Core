using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        DataTableAdapter PrfAlbaranSap_P(DataTableRequest dr);
        PrfAlbaranSapCE PrfAlbaranSap_S(PrfAlbaranFilter obj);
        List<PrfAlbaranCaliberSapCE> PrfAlbaranCaliberSap_S(PrfAlbaranFilter obj);
        List<PrfAlbaranCardCode> PrfAlbaranExtracDataSap(PrfAlbaranSapLotCE obj);
        PrfAlbaranSap PrfAlbaranSapAnulate_U(PrfAlbaranSap obj);
        DataTable PrfAlbaranSap_R(DataTableRequest dr);
        PrfAlbaranSapCE PrfAlbaranSap_verifSap(PrfAlbaranSap obj);
    }
}
