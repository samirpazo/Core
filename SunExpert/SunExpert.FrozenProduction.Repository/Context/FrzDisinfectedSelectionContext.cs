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
        public DataTableAdapter FrzDisinfectedSelection_P(DataTableRequest dt)
        {
            FrzDisinfectedSelectionCE obj = dt.GetFilter<FrzDisinfectedSelectionCE>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzDisinfectedSelection_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("DateInitial", obj.DateInitial)
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzDisinfectedSelectionCE> list = ObjContext.Translate<FrzDisinfectedSelectionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }
        #endregion


        #region Listar lotes recepcionados y calibrados
        public List<FrzLotReceptionCalibratedCE> FrzLotReceptionCalibrated_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzLotReceptionCalibrated_L"
                );

            return ObjContext.Translate<FrzLotReceptionCalibratedCE>(reader).ToList();
        }
        #endregion


        #region Paginar todas las parihuelas que estan siendo calibradas ahora
        public DataTableAdapter FrzLotProdCalibratedSupply_PagToday(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzLotProdCalibratedSupply_PagToday"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzLotProdCalibratedSupplyCE> list = ObjContext.Translate<FrzLotProdCalibratedSupplyCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }
        #endregion


        #region List
        public List<FrzDisinfectedSelectionCE> FrzDisinfectedSelection_L(FrzDisinfectedSelectionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzDisinfectedSelection_L"
                    , SqlHelper.SqlParameter("LcsID", obj.LcsID)
                );

            return ObjContext.Translate<FrzDisinfectedSelectionCE>(reader).ToList();
        }
        #endregion


        #region Obtener datos para ReportePdf
        public FrzDisinfectedSelectionHeadReportCE FrzDisinfectedSelection_ReportPdf(FrzDisinfectedSelectionCE dr)
        {
            FrzDisinfectedSelectionHeadReportCE obj = new FrzDisinfectedSelectionHeadReportCE();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzDisinfectedSelection_ReportFormatHeadPdf",
                    SqlHelper.SqlParameter("DateInitial", dr.DateInitial)
                );

            obj = ObjContext.Translate<FrzDisinfectedSelectionHeadReportCE>(reader).FirstOrDefault();

            if (obj == null)
            {
                return null;
            }

            var reader2 = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzDisinfectedSelection_ReportFormatPdf",
                    SqlHelper.SqlParameter("DateInitial", dr.DateInitial)
                );

            obj.details = ObjContext.Translate<FrzDisinfectedSelectionCE>(reader2).ToList();

            return obj;

        }
        #endregion

    }
}
