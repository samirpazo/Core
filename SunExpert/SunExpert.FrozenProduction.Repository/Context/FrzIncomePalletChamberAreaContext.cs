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
        public DataTableAdapter FrzIncomePalletAreaChamber_P(DataTableRequest dt)
        {
            FrzIncomePalletChamberAreaCE abb = dt.GetFilter<FrzIncomePalletChamberAreaCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzIncomePalletAreaChamber_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", abb.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", abb.DateEnd));

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzIncomePalletChamberAreaCE> list = ObjContext.Translate<FrzIncomePalletChamberAreaCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public int FrzIncomePalletAreaChamber_I(FrzIncomePalletChamberAreaCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzIncomePalletAreaChamber_I"
                    //, SqlHelper.SqlParameter("PapID", obj.PapID)
                    , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
                    , SqlHelper.SqlParameter("TypeEntry", obj.TypeEntry)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );
            return 0;
        }
        public int FrzIncomePalletAreaChamber_U(FrzIncomePalletChamberAreaCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzIncomePalletAreaChamber_U"
                    , SqlHelper.SqlParameter("PacID", obj.PacID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }



        public List<FrzChamberIncomePalletCE> FrzIncomePalletAreaChamber_returnPallet(FrzIncomePalletChamberAreaCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzIncomePalletAreaChamber_returnPallet"
                     , SqlHelper.SqlParameter("CumID", obj.CumID)
                     , SqlHelper.SqlParameter("CbdID", obj.CbdID)
                     , SqlHelper.SqlParameter("ListTypesCultive", obj.ListTypesCultive)
                     , SqlHelper.SqlParameter("ListTypesCut", obj.ListTypesCut)
                     , SqlHelper.SqlParameter("ListTypesPacking", obj.ListTypesPacking)
                     , SqlHelper.SqlParameter("CmaID", obj.CmaID)
                     , SqlHelper.SqlParameter("PapID", 0)
                     , SqlHelper.SqlParameter("ListCumID", obj.ListCumID)
            );

            List<FrzChamberIncomePalletCE> ListPallet = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();
            foreach (var item in ListPallet)
            {
                item.palletDetailCEs = getpalletDetailPrepacking(item.CipID);
            }
            return ListPallet;
        }

        public List<FrzChamberIncomePalletDetailCE> getPalletDetails(FrzChamberIncomePalletCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzIncomePalletAreaChamber_returnPalletDetail"
                    , SqlHelper.SqlParameter("CipID", item.CipID));

            return ObjContext.Translate<FrzChamberIncomePalletDetailCE>(reader).ToList();
        }

        public List<FrzChamberIncomePalletCE> FrzChamberIncomePallet_searchpallet(FrzChamberIncomePallet item)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzChamberIncomePallet_searchpallet"
                    , SqlHelper.SqlParameter("PalletGroupID", item.PalletGroupID)
                    , SqlHelper.SqlParameter("CumID", item.CumID)
                    , SqlHelper.SqlParameter("TypePacking", item.TypePacking)
                    , SqlHelper.SqlParameter("TypeCut", item.TypeCut)
                    , SqlHelper.SqlParameter("TraceabilityID", item.TraceabilityID)
                    , SqlHelper.SqlParameter("StateFinal", item.StateFinal)
                    );

            return ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();
        }


    }
}
