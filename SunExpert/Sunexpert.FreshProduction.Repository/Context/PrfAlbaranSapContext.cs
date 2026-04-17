using System.Collections.Generic;
using System.Data;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfAlbaranSap_P(DataTableRequest dt)
        {
            PrfAlbaranFilter obj = dt.GetFilter<PrfAlbaranFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaranSap_P"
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
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfAlbaranSapLotCE> list = ObjContext.Translate<PrfAlbaranSapLotCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<PrfAlbaranCardCode> PrfAlbaranExtracDataSap(PrfAlbaranSapLotCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfAlbaranExtracData_L"
                , SqlHelper.SqlParameter("PrdCardCode", obj.PrdCardCode)
                );

            List<PrfAlbaranCardCode> list = ObjContext.Translate<PrfAlbaranCardCode>(reader).ToList();

            return list;
        }

        public PrfAlbaranSapCE PrfAlbaranSap_S(PrfAlbaranFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaranSap_S"
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
            );

            return ObjContext.Translate<PrfAlbaranSapCE>(reader).FirstOrDefault();
        }
        public List<PrfAlbaranCaliberSapCE> PrfAlbaranCaliberSap_S(PrfAlbaranFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaranCaliberSap_S"
                , SqlHelper.SqlParameter("CtgID", obj.CtgID)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            );

            return ObjContext.Translate<PrfAlbaranCaliberSapCE>(reader).ToList();
        }
        public PrfAlbaranSap PrfAlbaranSapAnulate_U(PrfAlbaranSap obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "PrfAlbaranSapAnulate_U"
                , SqlHelper.SqlParameter("AlsID", obj.AlsID)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
            );

            return obj;

        }

        #region Albaran - Reporte
        public DataTable PrfAlbaranSap_R(DataTableRequest dt)
        {
            PrfAlbaranFilter obj = dt.GetFilter<PrfAlbaranFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAlbaranSap_R"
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
        public PrfAlbaranSapCE PrfAlbaranSap_verifSap(PrfAlbaranSap obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "PrfAlbaranSap_verifSap",
                    SqlHelper.SqlParameter("AlsID", obj.AlsID),
                    SqlHelper.SqlParameter("RcfID", obj.RcfID)
                );

            PrfAlbaranSapCE dta = ObjContext.Translate<PrfAlbaranSapCE>(reader).FirstOrDefault();

            return dta;

        }
    }
}
