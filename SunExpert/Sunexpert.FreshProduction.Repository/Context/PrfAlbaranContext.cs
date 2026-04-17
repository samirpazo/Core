using System.Collections.Generic;
using System.Data;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public List<PrfLotReceptionFreshCE> PrfAlbaranSAP_LotReceptionFresh(int RcfID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfAlbaranSAP_LotReceptionFresh"
                , SqlHelper.SqlParameter("RcfID", RcfID)
                );

            List<PrfLotReceptionFreshCE> list = ObjContext.Translate<PrfLotReceptionFreshCE>(reader).ToList();

            return list;
        }

        public List<PrfReceptionFreshData> getDataPrfReceptionFresh_L(int RcfID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfGetDataPrfReceptionFresh_L"
                , SqlHelper.SqlParameter("RcfID", RcfID)
                );

            List<PrfReceptionFreshData> list = ObjContext.Translate<PrfReceptionFreshData>(reader).ToList();

            return list;
        }

        public List<PrfTasProducerData> getDataTasProducer_L(string PrsDocumentNumber)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfGetDataTasProducer_L"
                , SqlHelper.SqlParameter("PrsDocumentNumber", PrsDocumentNumber)
                );

            List<PrfTasProducerData> list = ObjContext.Translate<PrfTasProducerData>(reader).ToList();

            return list;
        }

        public List<PrfAlbaranCardCode> PrfAlbaranExtracData(PrfAlbaranLotCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfAlbaranExtracData_L"
                , SqlHelper.SqlParameter("PrdCardCode", obj.PrdCardCodeResponsable)
                );

            List<PrfAlbaranCardCode> list = ObjContext.Translate<PrfAlbaranCardCode>(reader).ToList();

            return list;
        }

        #region Albaran - Paginated
        public DataTableAdapter PrfAlbaran_P(DataTableRequest dt)
        {
            PrfAlbaranFilter obj = dt.GetFilter<PrfAlbaranFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaran_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                //, SqlHelper.SqlParameter("FltID", obj.FltID)
                , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                , SqlHelper.SqlParameter("VrtID", obj.VrtID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("FilterAll", obj.All)
                , SqlHelper.SqlParameter("AlbStatusSap", obj.AlbStatusSap)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfAlbaranLotCE> list = ObjContext.Translate<PrfAlbaranLotCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

        #endregion

        #region Albaran - Reporte
        public DataTable PrfAlbaran_R(DataTableRequest dt)
        {
            PrfAlbaranFilter obj = dt.GetFilter<PrfAlbaranFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaran_R"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
                , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
                , SqlHelper.SqlParameter("VrtID", obj.VrtID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
                , SqlHelper.SqlParameter("FilterAll", obj.All)
            );

            DataTable rta = new DataTable();
            rta.Load(reader);
            return rta;
        }

        #endregion

        #region Albaran - Search Albaran
        public PrfAlbaranCE PrfAlbaran_S(PrfAlbaranFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaran_S"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
            );

            return ObjContext.Translate<PrfAlbaranCE>(reader).FirstOrDefault();
        }
        #endregion

        #region Albaran - Search Caliber
        public List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S(PrfAlbaranFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaranCaliber_S"
                , SqlHelper.SqlParameter("CtgID", obj.CtgID)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            );

            return ObjContext.Translate<PrfAlbaranCaliberCE>(reader).ToList();
        }

        public List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_S_SAP(PrfAlbaranFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaranCaliberSap_S"
                , SqlHelper.SqlParameter("CtgID", obj.CtgID)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            );

            return ObjContext.Translate<PrfAlbaranCaliberCE>(reader).ToList();
        }

        #endregion

        #region Albaran - Search Quality
        public List<PrfAlbaranQualityCE> PrfAlbaranQuality_S(PrfAlbaranFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaranQuality_S"
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
            );

            return ObjContext.Translate<PrfAlbaranQualityCE>(reader).ToList();
        }
        #endregion

        #region Albaran-Anulate
        public PrfAlbaran PrfAlbaranAnulate_U(PrfAlbaran obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "PrfAlbaranAnulate_U"
                , SqlHelper.SqlParameter("AlbID", obj.AlbID)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
            );

            return obj;

        }
        #endregion



        public List<TasPaymentCategoryCE> PrfAlbaran_GetSizeByCrop(int TypeCultive)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfAlbaran_GetSizeByCrop",
                SqlHelper.SqlParameter("TypeCultive", TypeCultive)
                );

            List<TasPaymentCategoryCE> dta = ObjContext.Translate<TasPaymentCategoryCE>(reader).ToList();

            return dta;

        }


        public List<PrfAlbaranCaliberCE> PrfAlbaranCaliber_ByLotProduction(PrfAlbaranFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfAlbaranCaliber_ByLotProduction",
                SqlHelper.SqlParameter("RcfID", obj.RcfID),
                SqlHelper.SqlParameter("CtgID", obj.CtgID)
                );

            List<PrfAlbaranCaliberCE> list = ObjContext.Translate<PrfAlbaranCaliberCE>(reader).ToList();

            return list;

        }


        public PrfPriceCE PrfAlbaran_LoadPriceInitial(PrfPriceLoadFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "PrfAlbaran_LoadPriceInitial",
                    SqlHelper.SqlParameter("FagID", filter.FagID),
                    SqlHelper.SqlParameter("ZonID", filter.ZonID),
                    SqlHelper.SqlParameter("PrdID", filter.PrdID),
                    SqlHelper.SqlParameter("MarID", filter.MarID)
                );

            PrfPriceCE dta = ObjContext.Translate<PrfPriceCE>(reader).FirstOrDefault();

            return dta;

        }


        #region Albaran - Cargar precios para albaran
        public List<PrfPriceCE> PrfAlbaran_LoadPrice(PrfPriceLoadFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfAlbaran_LoadPrice",
                    SqlHelper.SqlParameter("RcfID", filter.RcfID),
                    SqlHelper.SqlParameter("IsDiscart", filter.IsDiscart)
                );

            return ObjContext.Translate<PrfPriceCE>(reader).ToList();
        }
        #endregion


        public PrfAlbaranCE PrfAlbaran_verifSap(PrfAlbaran obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "PrfAlbaran_verifSap",
                    SqlHelper.SqlParameter("AlbID", obj.AlbID),
                    SqlHelper.SqlParameter("RcfID", obj.RcfID)
                );

            PrfAlbaranCE dta = ObjContext.Translate<PrfAlbaranCE>(reader).FirstOrDefault();

            return dta;

        }
    }
}
