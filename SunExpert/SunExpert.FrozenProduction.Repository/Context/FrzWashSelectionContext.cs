using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        #region Paginación
        public DataTableAdapter FrzWashSelection_P(DataTableRequest dt)
        {
            FrzWashSelectionCE obj = dt.GetFilter<FrzWashSelectionCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzWashSelection_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("DateInitial", obj.DateInitial)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzWashSelectionCE> list = ObjContext.Translate<FrzWashSelectionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }
        #endregion


        #region Listar todos los lotes que estan siendo calibrados
        public List<FrzReceptionFrozenSapCE> FrzWashSelection_LotCalibratedToday(FrzWashSelectionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzWashSelection_LotCalibratedToday",
                   SqlHelper.SqlParameter("DateInitial", obj.DateInitial)
               //SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               );

            List<FrzReceptionFrozenSapCE> list = ObjContext.Translate<FrzReceptionFrozenSapCE>(reader).ToList();

            return list;
        }
        #endregion


        #region Reporte PDF
        public FrzWashSelectionHeadReportCE FrzWashSelection_ReportPdf(FrzWashSelectionCE dr)
        {
            FrzWashSelectionHeadReportCE obj = new FrzWashSelectionHeadReportCE();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzWashSelection_ReportPdfHead",
                    SqlHelper.SqlParameter("DateInitial", dr.DateInitial)
                );

            obj = ObjContext.Translate<FrzWashSelectionHeadReportCE>(reader).FirstOrDefault();

            if (obj == null)
            {
                return obj;
            }
            var reader2 = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzWashSelection_ReportPrfDetail",
                    SqlHelper.SqlParameter("DateInitial", dr.DateInitial)
                );

            obj.details = ObjContext.Translate<FrzWashSelectionCE>(reader2).ToList();

            return obj;

        }
        #endregion

    }
}
