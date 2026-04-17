using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        #region Tunnel Paginado
        public DataTableAdapter FrzMadurationTunnel_P(DataTableRequest dt)
        {
            FrzTunnelMadurationCE usr = dt.GetFilter<FrzTunnelMadurationCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                    , "FrzTunnelMaduration_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );


            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzTunnelMadurationCE> list = ObjContext.Translate<FrzTunnelMadurationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion


        #region Tunnel -Listar todos

        public List<FrzTunnelMadurationCE> FrzTunnelMaturation_L(FrzTunnelMaturationFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzTunnelMaturation_L"
                //SqlHelper.SqlParameter("FtmID", obj.FtmID),
                //SqlHelper.SqlParameter("Search", obj.Search)
                );

            List<FrzTunnelMadurationCE> list = ObjContext.Translate<FrzTunnelMadurationCE>(reader).ToList();

            return list;
        }
        #endregion


        #region Listar todas las cámaras

        public List<FrzChamberMadurationCE> FrzChamberMaduration_L(FrzTunnelMaturationFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzCoolingChamberMaturation_L"
                );

            List<FrzChamberMadurationCE> list = ObjContext.Translate<FrzChamberMadurationCE>(reader).ToList();

            foreach (var item in list)
            {
                item.TonsInDay = FrzTonsInDay_L(item.CchID, "camaras");
            }

            return list;
        }
        #endregion

        #region Listar todas las californianos

        public List<FrzCalifornianMadurationCE> FrzCalifornianMaduration_L(FrzTunnelMaturationFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzCalifornianMaturation_L"
                );
            List<FrzCalifornianMadurationCE> list = ObjContext.Translate<FrzCalifornianMadurationCE>(reader).ToList();

            foreach (var item in list)
            {
                item.TonsInDay = FrzTonsInDay_L(item.ClfID, "californiano");
            }

            return list;
        }
        #endregion

        #region Listar todas las ambientes

        public List<FrzEnvironmentMadurationCE> FrzEnvironmentMaduration_L(FrzTunnelMaturationFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzEnvironmentMaturation_L"
                );

            List<FrzEnvironmentMadurationCE> list = ObjContext.Translate<FrzEnvironmentMadurationCE>(reader).ToList();

            foreach (var item in list)
            {
                item.TonsInDay = FrzTonsInDay_L(item.MamID, "plataforma");
            }

            return list;
        }
        #endregion

        #region Listar toneladas por dia

        public List<FrzTonsInDayCE> FrzTonsInDay_L(int PalletID, string pallet)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzTonsInDay_L"
                    , SqlHelper.SqlParameter("PalletID", PalletID)
                    , SqlHelper.SqlParameter("pallet", pallet)
                );

            List<FrzTonsInDayCE> listFrzTonsInDayCE = ObjContext.Translate<FrzTonsInDayCE>(reader).ToList();
            List<FrzTonsInDayCE> list = new List<FrzTonsInDayCE>();
            foreach (var item in listFrzTonsInDayCE)
            {
                if (item.TotalTonelada != null)
                {
                    list.Add(item);
                }
            }

            return list;
        }
        #endregion

        public FrzMaturationTunnelEntryPallet FrzMaturationTunnelChange_Save(FrzMaturationTunnelEntryPallet frz)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzMaturationTunnelChange_U"
                , SqlHelper.SqlParameter("LlpID", frz.LlpID)
                , SqlHelper.SqlParameter("FtmID", frz.FtmID)
                , SqlHelper.SqlParameter("SecStatus", frz.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", frz.UsrCreateID)
                , SqlHelper.SqlParameter("UsrUpdateID", frz.UsrUpdateID)
                , SqlHelper.SqlParameter("TypeStateMp", frz.TypeStateMp));


            return frz;

        }

        public FrzMaturationChamberEntryPallet FrzMaturationChamberChange_Save(FrzMaturationChamberEntryPallet frz)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzMaturationChamberChange_U"
                , SqlHelper.SqlParameter("LlpID", frz.LlpID)
                , SqlHelper.SqlParameter("CchID", frz.CchID)
                , SqlHelper.SqlParameter("SecStatus", frz.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", frz.UsrCreateID)
                , SqlHelper.SqlParameter("UsrUpdateID", frz.UsrUpdateID)
                , SqlHelper.SqlParameter("TypeStateMp", frz.TypeStateMp));


            return frz;

        }

        public FrzMaturationCalifornianEntryPallet FrzMaturationCalifornianChange_Save(FrzMaturationCalifornianEntryPallet frz)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzMaturationCalifornianChange_U"
                , SqlHelper.SqlParameter("LlpID", frz.LlpID)
                , SqlHelper.SqlParameter("ClfID", frz.ClfID)
                , SqlHelper.SqlParameter("SecStatus", frz.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", frz.UsrCreateID)
                , SqlHelper.SqlParameter("UsrUpdateID", frz.UsrUpdateID)
                );


            return frz;

        }

        public FrzMaturationEnvironmentEntryPallet FrzMaturationEnvironmentChange_Save(FrzMaturationEnvironmentEntryPallet frz)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzMaturationEnvironmentChange_U"
                , SqlHelper.SqlParameter("LlpID", frz.LlpID)
                , SqlHelper.SqlParameter("MamID", frz.MamID)
                , SqlHelper.SqlParameter("SecStatus", frz.SecStatus)
                , SqlHelper.SqlParameter("UsrCreateID", frz.UsrCreateID)
                , SqlHelper.SqlParameter("UsrUpdateID", frz.UsrUpdateID)
                );


            return frz;

        }

    }
}
