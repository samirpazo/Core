using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public FrzChamberDispatchTunnelsCE FrzChamberPalletLosses_L(FrzChamberPalletLossesCE obj)
        {
            var palletts = new FrzChamberDispatchTunnelsCE();
            var reader = SqlHelper.ExecuteDataReader(this, "FrzChamberPalletLosses_L"
                , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID));



            palletts.Pallets = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();
            reader.NextResult();
            foreach (var item in palletts.Pallets)
            {
                item.palletDetailCEs = getpalletDetailCEs(item.CipID);
                /*foreach (var x in item.PalletsGroups)
                {*/
                //item.PalletsGroupsIn = FrzChamberIncomePallet_PalletGroupIn(item);
                /*}*/
                //foreach (var i in palletts.Pallets)
                //{
                //    i.PalletsGroupsIDpacking = FrzChamberIncomePallet_PalletGroup_Packing(i);
                //}
            }

            return palletts;

        }

        public int FrzChamberPalletLosses_I(FrzChamberIncomePalletDetailCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzChamberPalletLosses_I"
                    , SqlHelper.SqlParameter("CipID", obj.CipID)
                    , SqlHelper.SqlParameter("CidID", obj.CidID)
                    , SqlHelper.SqlParameter("TotalBox", obj.TotalBox)
                    , SqlHelper.SqlParameter("TotalBagWeight", obj.TotalBagWeight)
                    //, SqlHelper.SqlParameter("Observations", obj.Observations)
                    //, SqlHelper.SqlParameter("UsrCreateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
                );
            return 0;
        }

        public List<FrzChamberPalletLossesDetailCE> FrzPackingArmedPalletDetail_L(int CipID)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingArmedPalletDetail_L"
               , SqlHelper.SqlParameter("CipID", CipID)
               );


            return ObjContext.Translate<FrzChamberPalletLossesDetailCE>(reader).ToList();
        }

        public DataTableAdapter FrzChamberPalletLosses_P(DataTableRequest dt)
        {
            FrzChamberPalletLossesCE ap = dt.GetFilter<FrzChamberPalletLossesCE>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzChamberPalletLosses_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", ap.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", ap.DateEnd)
                , SqlHelper.SqlParameter("PalletGroupID", ap.PalletGroupID)
                , SqlHelper.SqlParameter("TypePacking", ap.TypePacking)
                , SqlHelper.SqlParameter("CumID", ap.CumID)
                , SqlHelper.SqlParameter("TypeCut", ap.TypeCut)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzChamberPalletLossesCE> list = ObjContext.Translate<FrzChamberPalletLossesCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzChamberPalletLossesCE> FrzIncomePalletAreaChamber_L(FrzChamberPalletLossesCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzIncomePalletAreaChamber_L"
               , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
               , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               );


            return ObjContext.Translate<FrzChamberPalletLossesCE>(reader).ToList();
        }
        //// listado de detalle de pallets agrupados
        ///
        public List<FrzChamberIncomePalletCE> FrzChamberIncomePallet_PalletGrp(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "FrzChamberIncomePallet_PalletGroup"

               , SqlHelper.SqlParameter("PalletGroupIDS", obj.PalletGroupIDS)
               , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
              );
            List<FrzChamberIncomePalletCE> list = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();

            return list;

        }
        public List<FrzChamberIncomePalletCE> FrzChamberIncomePallet_PalletGrpCmr(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "FrzChamberIncomePallet_PalletGroupIn"

               , SqlHelper.SqlParameter("PalletGroupIDS", obj.PalletGroupIDS)
              );
            List<FrzChamberIncomePalletCE> list = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();

            return list;
        }
        public List<FrzChamberIncomePalletCE> FrzChamberIncomePallet_PalletGrpPacking(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "FrzChamberIncomePallet_PalletGroup_Packing"

               , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
              );
            List<FrzChamberIncomePalletCE> list = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();

            return list;
        }

    }
}
