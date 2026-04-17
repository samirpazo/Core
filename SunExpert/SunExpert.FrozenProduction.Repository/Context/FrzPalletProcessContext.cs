using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        #region Listar pallets listos para pasar a desinfección
        public List<FrzPalletProcessCE> FrzPalletProcess_L(FrzPalletProcessFilterCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzPalletProcess_L"
                    , SqlHelper.SqlParameter("DateBegin", filter.DateBegin)
                    , SqlHelper.SqlParameter("DateEnd", filter.DateEnd)
                    , SqlHelper.SqlParameter("TypeTurn", filter.TypeTurn)
                );
            List<FrzPalletProcessCE> list = ObjContext.Translate<FrzPalletProcessCE>(reader).ToList();
            return list;
        }
        #endregion


        public DataTableAdapter FrzPalletProcess_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPalletProcess_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzPalletProcessCE> list = ObjContext.Translate<FrzPalletProcessCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzLotProductionSelectionPalletSendCE> FrzPalletProcess_PrintQR(FrzPalletProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzPalletProcess_PrintQR",
                    SqlHelper.SqlParameter("PprID", obj.PprID)
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletSendCE>(reader).ToList();
        }


        #region Obtener información del pallet procesado por ID
        public FrzPalletProcessCE FrzPalletProcess_Search(FrzPalletProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzPalletProcess_Search",
                    SqlHelper.SqlParameter("PprID", obj.PprID)
                );

            return ObjContext.Translate<FrzPalletProcessCE>(reader).FirstOrDefault();
        }
        #endregion


    }
}
