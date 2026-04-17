using System.Collections.Generic;
using System.Data;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        public List<PrfLotReceptionFreshCE> PrfAlbaranSAP_LotReceptionFresh(int LprID)
        {
            return _DbContext.PrfAlbaranSAP_LotReceptionFresh(LprID);
        }

        public List<PrfReceptionFreshData> getDataPrfReceptionFresh_L(int RcfID)
        {
            return _DbContext.getDataPrfReceptionFresh_L(RcfID);
        }
        
        public List<PrfAlbaranCardCode> PrfAlbaranExtracData(PrfAlbaranLotCE obj)
        {
            return _DbContext.PrfAlbaranExtracData(obj);
        }
        
        public List<PrfTasProducerData> getDataTasProducer_L(string PrsDocumentNumber)
        {
            return _DbContext.getDataTasProducer_L(PrsDocumentNumber);
        }

        #region Albaran - Paginated
        public DataTableAdapter PrfAlbaran_P(DataTableRequest dt)
        {
            return _DbContext.PrfAlbaran_P(dt);
        }
        #endregion

        #region Albaran - Reporte
        public DataTable PrfAlbaran_R(DataTableRequest dt)
        {
            return _DbContext.PrfAlbaran_R(dt);
        }
        #endregion

        #region Albaran - Search Albaran
        public PrfAlbaranCE PrfAlbaran_S(PrfAlbaranFilter obj)
        {
            return _DbContext.PrfAlbaran_S(obj);
        }
        #endregion

        #region Albaran - Search Caliber
        public List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S(PrfAlbaranFilter obj)
        {
            return _DbContext.PrfAlbaranCaliber_S(obj);
        }

        public List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S_SAP(PrfAlbaranFilter obj)
        {
            return _DbContext.PrfAlbaranCaliber_S_SAP(obj);
        }
        #endregion

        #region Albaran - Search Quality
        public List<PrfAlbaranQualityCE> PrfAlbaranQuality_S(PrfAlbaranFilter obj)
        {
            return _DbContext.PrfAlbaranQuality_S(obj);
        }
        #endregion

        #region Albaran - Anulate
        public PrfAlbaran PrfAlbaranAnulate_U(PrfAlbaran obj)
        {
            return _DbContext.PrfAlbaranAnulate_U(obj);
        }
        #endregion


        public List<TasPaymentCategoryCE> PrfAlbaran_GetSizeByCrop(int TypeCultive)
        {
            return _DbContext.PrfAlbaran_GetSizeByCrop(TypeCultive);
        }


        public List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_ByLotProduction(PrfAlbaranFilter obj)
        {
            return _DbContext.PrfAlbaranCaliber_ByLotProduction(obj);
        }


        public PrfPriceCE PrfAlbaran_LoadPriceInitial(PrfPriceLoadFilter filter)
        {
            return _DbContext.PrfAlbaran_LoadPriceInitial(filter);
        }


        #region - Cargar precios para albaran
        public List<PrfPriceCE> PrfAlbaran_LoadPrice(PrfPriceLoadFilter filter)
        {
            return _DbContext.PrfAlbaran_LoadPrice(filter);
        }
        #endregion

        public PrfAlbaranCE PrfAlbaran_verifSap(PrfAlbaran obj)
        {
            return _DbContext.PrfAlbaran_verifSap(obj);
        }
    }
}
