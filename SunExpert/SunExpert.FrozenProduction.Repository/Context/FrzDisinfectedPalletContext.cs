using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzDisinfectedPallet_P(DataTableRequest dt)
        {
            //FrzCoolingChamberCE usr = dt.GetFilter<FrzCoolingChamberCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzDisinfectedPallet_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzDisinfectedPalletCE> list = ObjContext.Translate<FrzDisinfectedPalletCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzDisinfectedPalletCE> FrzDisinfectedPalletSelection_P()
        {
            //FrzCoolingChamberCE usr = dt.GetFilter<FrzCoolingChamberCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzDisinfectedPalletSelection_P"
                );

            return ObjContext.Translate<FrzDisinfectedPalletCE>(reader).ToList();

        }


        public FrzDisinfectedPallet FrzDisinfectedPalletSelection_I(FrzDisinfectedPallet obj)
        {

            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzDisinfectedPalletSelection_I",
                    SqlHelper.SqlParameter("LlpID", obj.LlpID),
                    SqlHelper.SqlParameter("TypeDisinfectant", obj.TypeDisinfectant),
                    SqlHelper.SqlParameter("DspOtherDisinfectant", obj.DspOtherDisinfectant),
                    SqlHelper.SqlParameter("DspInitialConcentration", obj.DspInitialConcentration),
                    SqlHelper.SqlParameter("DspRepowering", obj.DspRepowering),
                    SqlHelper.SqlParameter("DspFinalConcentration", obj.DspFinalConcentration),
                    SqlHelper.SqlParameter("DspDiveTime", obj.DspDiveTime),
                    SqlHelper.SqlParameter("TypeCorrelativeAction", obj.TypeCorrelativeAction),
                    SqlHelper.SqlParameter("TypeWaterLevel", obj.TypeWaterLevel),
                    SqlHelper.SqlParameter("SecStatus", obj.SecStatus),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                    SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID),
                    SqlHelper.SqlParameter("DspObservation", obj.DspObservation),
                    SqlHelper.SqlParameter("SlsID", obj.SlsID),
                    SqlHelper.SqlParameter("DspHour", obj.DspHour)
                );

            return obj;
        }


        #region Actualizar pallet de Desinfección II
        public FrzDisinfectedPallet FrzDisinfectedPalletSelection_U(FrzDisinfectedPallet obj)
        {

            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzDisinfectedPalletSelection_U",
                    SqlHelper.SqlParameter("DspID", obj.DspID),
                    SqlHelper.SqlParameter("LlpID", obj.LlpID),
                    SqlHelper.SqlParameter("TypeDisinfectant", obj.TypeDisinfectant),
                    SqlHelper.SqlParameter("DspOtherDisinfectant", obj.DspOtherDisinfectant),
                    SqlHelper.SqlParameter("DspInitialConcentration", obj.DspInitialConcentration),
                    SqlHelper.SqlParameter("DspRepowering", obj.DspRepowering),
                    SqlHelper.SqlParameter("DspFinalConcentration", obj.DspFinalConcentration),
                    SqlHelper.SqlParameter("DspDiveTime", obj.DspDiveTime),
                    SqlHelper.SqlParameter("TypeCorrelativeAction", obj.TypeCorrelativeAction),
                    SqlHelper.SqlParameter("TypeWaterLevel", obj.TypeWaterLevel),
                    SqlHelper.SqlParameter("SecStatus", obj.SecStatus),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID),
                    SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID),
                    SqlHelper.SqlParameter("DspObservation", obj.DspObservation),
                    SqlHelper.SqlParameter("SlsID", obj.SlsID),
                    SqlHelper.SqlParameter("DspHour", obj.DspHour)
                );

            return obj;
        }
        #endregion

        public List<FrzDisinfectedPalletCE> FrzDisinfectedPallet_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "FrzDisinfectedPallet_List");
            return ObjContext.Translate<FrzDisinfectedPalletCE>(reader).ToList();
        }


        #region Obtener datos para ReportePdf
        public FrzDisinfectedPalletSelectionHeadReportCE FrzDisinfectedPalletSelection_ReportPdf(FrzDisinfectedPalletCE dr)
        {
            FrzDisinfectedPalletSelectionHeadReportCE obj = new FrzDisinfectedPalletSelectionHeadReportCE();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzDisinfectedPalletSelection_ReportFormatHeadPdf",
                    SqlHelper.SqlParameter("DateInitial", dr.DateInitial)
                );

            obj = ObjContext.Translate<FrzDisinfectedPalletSelectionHeadReportCE>(reader).FirstOrDefault();

            if (obj == null)
            {
                return null;
            }

            var reader2 = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzDisinfectedPalletSelection_ReportFormatPdf",
                    SqlHelper.SqlParameter("DateInitial", dr.DateInitial)
                );

            obj.details = ObjContext.Translate<FrzDisinfectedPalletCE>(reader2).ToList();

            return obj;

        }
        #endregion

    }
}
