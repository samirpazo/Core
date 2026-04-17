using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {

        bool LoadSAPAlbaran(SecUserSAPCE userSAP, PrfAlbaranLotCE alb);
        Task<bool> LoadSAPAlbaranPrf_API(SecUserSAPCE userSAP, PrfAlbaranLotCE alb);

        List<PrfPriceCE> PrfAlbaran_LoadPrice(PrfPriceLoadFilter filter);

        #region Albaran - Paginated
        DataTableAdapter PrfAlbaran_P(DataTableRequest dr);
        #endregion

        #region Albaran - Reporte
        DataTable PrfAlbaran_R(DataTableRequest dr);
        #endregion



        #region Albaran - Save
        PrfAlbaran PrfAlbaran_I(PrfAlbaran obj);
        #endregion

        #region Albaran - Anulate
        PrfAlbaran PrfAlbaranAnulate_U(PrfAlbaran obj);
        #endregion

        #region Albaran - Search Albaran
        PrfAlbaranCE PrfAlbaran_S(PrfAlbaranFilter obj);
        #endregion

        #region Albaran - Search Quality
        List<PrfAlbaranQualityCE> PrfAlbaranQuality_S(PrfAlbaranFilter obj);
        #endregion

        #region Albaran - Search Caliber
        List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S(PrfAlbaranFilter obj);
        #endregion
        #region AlbaranSap - Search Caliber
        List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S_SAP(PrfAlbaranFilter obj);
        #endregion

        PrfAlbaranCE PrfAlbaran_verifSap(PrfAlbaran obj);
    }
}
