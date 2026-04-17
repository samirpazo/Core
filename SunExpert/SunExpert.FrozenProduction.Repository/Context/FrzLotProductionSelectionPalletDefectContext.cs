using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzLotProductionSelectionPalletDefect_P(DataTableRequest dt)
        {
            FrzLotProductionSelectionPalletDefectCE usr = dt.GetFilter<FrzLotProductionSelectionPalletDefectCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzLotProductionSelectionPalletDefect_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                //, SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzLotProductionSelectionPalletDefectCE> list = ObjContext.Translate<FrzLotProductionSelectionPalletDefectCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzLotProductionSelectionPalletDefectCE> FrzLotProductionSelectionPalletDefect_L(FrzLotProductionSelectionPalletDefectCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzLotProductionSelectionPalletDefect_L"
                , SqlHelper.SqlParameter("LlpID", obj.LlpID)
                );

            return ObjContext.Translate<FrzLotProductionSelectionPalletDefectCE>(reader).ToList();
        }

    }
}
