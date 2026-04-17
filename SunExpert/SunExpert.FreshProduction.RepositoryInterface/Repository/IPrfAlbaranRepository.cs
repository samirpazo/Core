using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using System.Collections.Generic;
using System.Data;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        List<PrfLotReceptionFreshCE> PrfAlbaranSAP_LotReceptionFresh(int LprID);
        List<PrfReceptionFreshData> getDataPrfReceptionFresh_L(int RcfID);
        List<PrfTasProducerData> getDataTasProducer_L(string PrsDocumentNumber);

        #region Albaran - Paginated
        DataTableAdapter PrfAlbaran_P(DataTableRequest dr);
        #endregion

        #region Albaran - Reporte
        DataTable PrfAlbaran_R(DataTableRequest dr);
        #endregion

        #region Albaran - Search Albaran
        PrfAlbaranCE PrfAlbaran_S(PrfAlbaranFilter obj);
        #endregion

        #region Albaran - Search Quality
        List<PrfAlbaranQualityCE> PrfAlbaranQuality_S(PrfAlbaranFilter obj);
        #endregion

        #region Albaran - Search Caliber
        List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S(PrfAlbaranFilter obj);
        List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S_SAP(PrfAlbaranFilter obj);
        List<PrfAlbaranCardCode> PrfAlbaranExtracData(PrfAlbaranLotCE obj);
        #endregion

        #region Albaran - Anulate
        PrfAlbaran PrfAlbaranAnulate_U(PrfAlbaran obj);
        #endregion

        List<TasPaymentCategoryCE> PrfAlbaran_GetSizeByCrop(int TypeCultive);


        List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_ByLotProduction(PrfAlbaranFilter obj);


        PrfPriceCE PrfAlbaran_LoadPriceInitial(PrfPriceLoadFilter filter);


        #region - Cargar precios para albaran
        List<PrfPriceCE> PrfAlbaran_LoadPrice(PrfPriceLoadFilter filter);
        #endregion

        PrfAlbaranCE PrfAlbaran_verifSap(PrfAlbaran obj);

    }
}
