using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        /*public FrzChamberIncomePalletCE FrzCameraIncomePallet_Search(int PapID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzCameraIncomePallet_Search",
                SqlHelper.SqlParameter("PapID", PapID)
                );

            FrzChamberIncomePalletCE dta = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).FirstOrDefault();

            return dta;
        }*/

        public List<FrzChamberIncomePalletCE> getTunnelChamber(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzChamberDispatchTunnels_L");
            //, SqlHelper.SqlParameter("CdtWarehouses",obj.CdtWarehouses));


            return ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();

        }

        public List<FrzChamberIncomePalletCE> getPalletBygroupID(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "getPalletBygroupID_L"
            , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID));

            List<FrzChamberIncomePalletCE> Pallets = new List<FrzChamberIncomePalletCE>();
            Pallets = ObjContext.Translate<FrzChamberIncomePalletCE>(reader).ToList();

            if (Pallets != null)
            {
                foreach (var item in Pallets)
                {
                    item.palletDetailCEs = getpalletDetailCEs(item.CipID);
                }
            }
            return Pallets;

        }

        private List<FrzChamberIncomePalletDetailCE> getpalletDetailCEs(int? cipID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "GetIncomePalletDetail"
            , SqlHelper.SqlParameter("CipID", cipID));


            return ObjContext.Translate<FrzChamberIncomePalletDetailCE>(reader).ToList();
        }

        private List<FrzChamberIncomePalletDetailCE> getpalletDetailPrepacking(int? cipID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "GetIncomePalletDetailPrepacking"
            , SqlHelper.SqlParameter("CipID", cipID));


            return ObjContext.Translate<FrzChamberIncomePalletDetailCE>(reader).ToList();
        }

        public FrzChamberIncomePalletCE getDataPallet(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "getPalletByCipID_L"
            , SqlHelper.SqlParameter("CipID", obj.CipID));


            return ObjContext.Translate<FrzChamberIncomePalletCE>(reader).FirstOrDefault();

        }


        /*public DataTableAdapter FrzAssingBingToLine_P(DataTableRequest dt)
        {
            FrzAssingBingToLineOutProcessCE abb = dt.GetFilter<FrzAssingBingToLineOutProcessCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzAssingBingToLineOutProcess_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                , SqlHelper.SqlParameter("DateBegin", abb.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", abb.DateEnd));

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzAssingBingToLineOutProcessCE> list = ObjContext.Translate<FrzAssingBingToLineOutProcessCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }*/

    }
}
