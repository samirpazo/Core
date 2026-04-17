using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzIncomePalletRepacking_P(DataTableRequest dt)
        {
            FrzIncomePalletRepackingCE abb = dt.GetFilter<FrzIncomePalletRepackingCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzIncomePalletRepacking_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", abb.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", abb.DateEnd));

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzIncomePalletRepackingCE> list = ObjContext.Translate<FrzIncomePalletRepackingCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public int FrzIncomePalletRepacking_I(FrzIncomePalletRepackingCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzIncomePalletRepacking_I"
                    , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
                    , SqlHelper.SqlParameter("TypeMotiveRepacking", obj.TypeMotiveRepacking)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }
        public int FrzIncomePalletRepacking_U(FrzIncomePalletRepackingCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzIncomePalletRepacking_U"
                    , SqlHelper.SqlParameter("FprID", obj.FprID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }

        public int FrzPackingAssingBingToTable_Repackaging(FrzIncomePalletRepackingCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingAssingBingToTable_Repackaging"

                    , SqlHelper.SqlParameter("TypeSend", obj.TypeSend)
                    , SqlHelper.SqlParameter("PwpID", obj.PwpID)
                    , SqlHelper.SqlParameter("PliID", obj.PliID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("FprID", obj.FprID)
                    , SqlHelper.SqlParameter("TraceabilityID", obj.TraceabilityID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("PapID", obj.PapID)
                    , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                );


            return 0;
        }

        public int FrzAssemblyBigBox_Repacking_U(FrzAssemblyBigBoxRepackingCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzAssemblyBigBox_Repacking_U"
                    , SqlHelper.SqlParameter("AbbID", obj.AbbID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("typeArmed", obj.typeArmed)
                );


            return 0;
        }

        public int FrzIncomePalletRepacking_SaveDetail(FrzChamberIncomePalletDetailCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzIncomePalletRepacking_Detail"
                    , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
                    , SqlHelper.SqlParameter("CidID", obj.CidID)
                    , SqlHelper.SqlParameter("TotalBox", obj.TotalBox)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("TotalBagWeight", obj.TotalBagWeight)
                    , SqlHelper.SqlParameter("TypeMotiveRepacking", obj.TypeMotiveRepacking)

                //, SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)

                );


            return 0;
        }
    }
}
