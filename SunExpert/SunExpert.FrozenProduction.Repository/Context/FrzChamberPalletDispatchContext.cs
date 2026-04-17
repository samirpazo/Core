using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public FrzChamberPalletDispatchCE FrzChamberPalletDispatch_I(FrzChamberPalletDispatchCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzChamberPalletDispatch_I"
                    , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );
            return obj;
        }
        public DataTableAdapter FrzChamberPalletDispatch_P(DataTableRequest dt)
        {
            FrzChamberPalletDispatchCE abb = dt.GetFilter<FrzChamberPalletDispatchCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzChamberPalletDispatch_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", abb.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", abb.DateEnd));

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzChamberPalletDispatchCE> list = ObjContext.Translate<FrzChamberPalletDispatchCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        /*public List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_L(FrzPackingResponsibleLinesCE obj) //FALTA SQL
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzPackingResponsibleLinesDetail_L");


            return ObjContext.Translate<FrzPackingResponsibleLinesCE>(reader).ToList();

        }*/


    }
}
