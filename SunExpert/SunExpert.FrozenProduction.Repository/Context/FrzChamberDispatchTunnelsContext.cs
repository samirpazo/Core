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
        public DataTableAdapter FrzChamberDispatchTunnels_P(DataTableRequest dt)
        {
            FrzChamberDispatchTunnels usr = dt.GetFilter<FrzChamberDispatchTunnels>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzChamberDispatchTunnels_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            //, SqlHelper.SqlParameter("TehID", usr.TehID)
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzChamberDispatchTunnelsCE> list = ObjContext.Translate<FrzChamberDispatchTunnelsCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_L(FrzChamberDispatchTunnels ptn)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberDispatchTunnels_L"
                , SqlHelper.SqlParameter("CdtWarehouses", ptn.CdtWarehouses)
                );

            List<FrzChamberDispatchTunnelsCE> list = ObjContext.Translate<FrzChamberDispatchTunnelsCE>(reader).ToList();

            return list;
        }

        public FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsDetail_L(FrzChamberDispatchTunnelsCE obj)
        {
            var tunnel = new FrzChamberDispatchTunnelsCE();
            var reader = SqlHelper.ExecuteDataReader(this
               , "FrzChamberDispatchTunnelsDetail_L"
               , SqlHelper.SqlParameter("CdtID", obj.CdtID)
               , SqlHelper.SqlParameter("NumberSide", obj.NumberSide)
                , SqlHelper.SqlParameter("NumberColumn", obj.NumberColumn)
                , SqlHelper.SqlParameter("Lane", obj.Lane)
                , SqlHelper.SqlParameter("CdlLevel", obj.CdlLevel)
                , SqlHelper.SqlParameter("NumberLanes", obj.NumberLanes)
                , SqlHelper.SqlParameter("NumberLevels", obj.NumberLevels)
                , SqlHelper.SqlParameter("PositionsLeve", obj.PositionsLeve)
                , SqlHelper.SqlParameter("SideID", obj.SideID)
               );

            tunnel.Levels = ObjContext.Translate<FrzchamberdispatchtunnelsLevelCE>(reader).ToList();

            reader.NextResult();

            tunnel.Pallets = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();
            //tunnel.PalletsGroups = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();

            foreach (var item in tunnel.Pallets)
            {
                item.palletDetailCEs = getpalletDetailCEs(item.CipID);

                //item.PalletsGroups = FrzChamberIncomePallet_PalletGroup(item);
                //foreach (var x in item.PalletsGroups)
                //{
                //    x.PalletsGroupsIn = FrzChamberIncomePallet_PalletGroupIn(x);
                //    /*foreach (var j in item.PalletsGroupsIn)
                //    {
                //        j.PalletsGroupsIDpacking = FrzChamberIncomePallet_PalletGroup_Packing(j);
                //    }*/
                //}
                //foreach (var i in item.PalletsGroups)
                //{
                //    i.PalletsGroupsIDpacking = FrzChamberIncomePallet_PalletGroup_Packing(i);
                //}
            }

            return tunnel;
        }



        public FrzChamberDispatchTunnelsCE FrzChamberDispatchTunnelsMoved_I(FrzChamberDispatchTunnelsCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberDispatchTunnelsMoved_I"
                , SqlHelper.SqlParameter("CipIDBefore", obj.CipID)
                //, SqlHelper.SqlParameter("CdtID", obj.CdtID)
                , SqlHelper.SqlParameter("NumberSide", obj.NumberSide)
                , SqlHelper.SqlParameter("NumberColumn", obj.NumberColumn)
                , SqlHelper.SqlParameter("Lane", obj.Lane)
                , SqlHelper.SqlParameter("CdlID", obj.CdlID)
                , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                , SqlHelper.SqlParameter("NumberLanes", obj.NumberLanes)
                , SqlHelper.SqlParameter("NumberLevels", obj.NumberLevels)
                , SqlHelper.SqlParameter("PositionsLeve", obj.PositionsLeve)
                , SqlHelper.SqlParameter("SideID", obj.SideID)
                , SqlHelper.SqlParameter("PalletLocation", obj.PalletLocation)
                , SqlHelper.SqlParameter("CdtID", obj.CdtID)
               );

            return ObjContext.Translate<FrzChamberDispatchTunnelsCE>(reader).FirstOrDefault();
        }

        public List<FrzChamberIncomePalletCE> FrzChamberIncomePallet_PalletGroup(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "FrzChamberIncomePallet_PalletGroup"

               , SqlHelper.SqlParameter("PalletGroupIDS", obj.PalletGroupIDS)
               , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
              );
            List<FrzChamberIncomePalletCE> list = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();

            return list;

        }
        public List<FrzChamberIncomePalletCE> FrzChamberIncomePallet_PalletGroupIn(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "FrzChamberIncomePallet_PalletGroupIn"

               , SqlHelper.SqlParameter("PalletGroupIDS", obj.PalletGroupIDS)
              );
            List<FrzChamberIncomePalletCE> list = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();

            return list;
        }
        public List<FrzChamberIncomePalletCE> FrzChamberIncomePallet_PalletGroup_Packing(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "FrzChamberIncomePallet_PalletGroup_Packing"

               , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
              );
            List<FrzChamberIncomePalletCE> list = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();

            return list;
        }

        public List<FrzChamberDispatchTunnelsCE> FrzChamberDispatchTunnels_PalletExternal(FrzChamberDispatchTunnelsCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "FrzChamberDispatchTunnels_PalletExternal"

               , SqlHelper.SqlParameter("CdtID", obj.CdtID)
              );
            List<FrzChamberDispatchTunnelsCE> list = ObjContext.Translate<FrzChamberDispatchTunnelsCE>(reader).ToList();

            return list;
        }



    }
}
