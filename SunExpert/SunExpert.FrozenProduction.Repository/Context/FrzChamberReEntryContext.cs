using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        /*public List<FrzChamberReEntryCE> FrzChamberPrePackingDispatch_L(FrzChamberReEntryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzChamberPrePackingDispatch_L");


            return ObjContext.Translate<FrzChamberReEntryCE>(reader).ToList();

        }

        public FrzChamberReEntryCE FrzChamberReEntry_I(FrzChamberReEntryCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzChamberReEntry_I"
                    , SqlHelper.SqlParameter("CdtID", obj.CdtID)
                    , SqlHelper.SqlParameter("CdtWarehouses", obj.CdtWarehouses)
                    , SqlHelper.SqlParameter("PppID", obj.PppID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );
            return obj;
        }*/

        public FrzChamberReEntryCE FrzChamberReEntryPallet_I(FrzChamberReEntryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberReEntryPallet_I"
                , SqlHelper.SqlParameter("TypePallet", obj.TypePallet)
                , SqlHelper.SqlParameter("CdtWareHouses", obj.CdtWarehouses)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
               );

            return ObjContext.Translate<FrzChamberReEntryCE>(reader).FirstOrDefault();
        }
        public List<FrzChamberReEntryCE> FrzChamberReEntryPallet_L(FrzChamberReEntryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzChamberReEntryPallet_L");


            return ObjContext.Translate<FrzChamberReEntryCE>(reader).ToList();

        }
        public FrzChamberReEntryCE FrzChamberReEntryPallet_U(FrzChamberReEntryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberReEntryPallet_U"
                , SqlHelper.SqlParameter("RepID", obj.RepID)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
               );

            return ObjContext.Translate<FrzChamberReEntryCE>(reader).FirstOrDefault();
        }

        public DataTableAdapter FrzChamberReEntry_P(DataTableRequest dt)
        {
            FrzChamberReEntryCE ap = dt.GetFilter<FrzChamberReEntryCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzChamberReEntry_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", ap.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", ap.DateEnd)
                , SqlHelper.SqlParameter("RepID", ap.RepID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzChamberReEntryCE> list = ObjContext.Translate<FrzChamberReEntryCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<FrzChamberReEntryCE> TasVariety_List(FrzChamberReEntryCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasVariety_List"
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                //, SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return ObjContext.Translate<FrzChamberReEntryCE>(reader).ToList();

        }


    }
}
