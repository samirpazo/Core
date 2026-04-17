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

        #region  Listar estado de maduración de tunnel
        public List<FrzMaturationStateCE> FrzMaturationState_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzMaturationState_L"
               );

            List<FrzMaturationStateCE> list = ObjContext.Translate<FrzMaturationStateCE>(reader).ToList();

            return list;

        }
        #endregion

        #region Obtener todos los Parihuelas dentro del Tunnel
        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPallet_L(FrzMaturationTunnelPalletFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationTunnelPallet_L",
                    SqlHelper.SqlParameter("FtmID", obj.FtmID),
                    SqlHelper.SqlParameter("LlpCorrelative", obj.LlpCorrelative),
                    SqlHelper.SqlParameter("TypeFrozenCategory", obj.TypeFrozenCategory),
                    SqlHelper.SqlParameter("TypeSelectionFrozen", obj.TypeSelectionFrozen),
                    SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop),
                    SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive),
                    SqlHelper.SqlParameter("VrtID", obj.VrtID),
                    SqlHelper.SqlParameter("CustomerGroup", obj.CustomerGroup)

                );

            List<FrzMaturationTunnelPalletCE> list = ObjContext.Translate<FrzMaturationTunnelPalletCE>(reader).ToList();

            return list;
        }

        #endregion

        #region Obtener todos los movimientos de parihuela en tunneles
        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPalletMovimients_L(FrzMaturationTunnelPalletFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationTunnelPalletMovimients_L",
                    SqlHelper.SqlParameter("LlpID", obj.LlpID)
                );

            List<FrzMaturationTunnelPalletCE> list = ObjContext.Translate<FrzMaturationTunnelPalletCE>(reader).ToList();

            return list;
        }

        #endregion

        #region Obtener datos de Parihuela para muestreo

        public FrzMaturationTunnelPalletCE FrzMaturationTunnelPallet_Search(int LlpID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzMaturationTunnelPallet_Search",
                SqlHelper.SqlParameter("LlpID", LlpID)
                );

            FrzMaturationTunnelPalletCE dta = ObjContext.Translate<FrzMaturationTunnelPalletCE>(reader).FirstOrDefault();

            return dta;
        }
        #endregion

        #region Obtener todos los Parihuelas dentro de cámaras
        public List<FrzMaturationChamberPalletCE> FrzMaturationChamberPallet_L(FrzMaturationChamberPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationChamberPallet_L",
                    SqlHelper.SqlParameter("CchID", obj.CchID),
                    SqlHelper.SqlParameter("LlpCorrelative", obj.LlpCorrelative),
                    SqlHelper.SqlParameter("TypeFrozenCategory", obj.TypeFrozenCategory),
                    SqlHelper.SqlParameter("TypeSelectionFrozen", obj.TypeSelectionFrozen),
                    SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop),
                    SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive),
                    SqlHelper.SqlParameter("VrtID", obj.VrtID),
                    SqlHelper.SqlParameter("CustomerGroup", obj.CustomerGroup)
                );

            List<FrzMaturationChamberPalletCE> list = ObjContext.Translate<FrzMaturationChamberPalletCE>(reader).ToList();

            return list;
        }

        #endregion

        #region Maturation - Mantenimiento de Tunnel

        #region Paginado

        public DataTableAdapter FrzMaturationTunnel_P(DataTableRequest dt)
        {
            FrzMaturationTunnelPalletCE usr = dt.GetFilter<FrzMaturationTunnelPalletCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzMaturationTunnel_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

                , SqlHelper.SqlParameter("MtpDateBegin", usr.MtpDateBegin)
                , SqlHelper.SqlParameter("MtpDateEnd", usr.MtpDateEnd)
                , SqlHelper.SqlParameter("MtpStatus", usr.MtpStatus)
                , SqlHelper.SqlParameter("sampling", usr.sampling)



                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzMaturationTunnelPalletCE> list = ObjContext.Translate<FrzMaturationTunnelPalletCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #endregion

        #endregion

        #region Pallets dentro de los destinos
        public List<PalletsInTunnelCE> FrzMaturationTunnelPallet_PalletsInside()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationTunnelPallet_PalletsInside"
                );

            return ObjContext.Translate<PalletsInTunnelCE>(reader).ToList();
        }
        #endregion

        #region ReIngreso
        public FrzMaturationTunnelPalletReEntry FrzMaturationTunnelPallet_ReEntry(FrzMaturationTunnelPalletReEntry obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationTunnelPallet_ReEntry",
                    SqlHelper.SqlParameter("MtpID", obj.MtpID),
                    SqlHelper.SqlParameter("MptQuantityJaba", obj.MptQuantityJaba),
                    SqlHelper.SqlParameter("MptWeight", obj.MptWeight),
                    SqlHelper.SqlParameter("MptWeightOld", obj.MptWeightOld),
                    SqlHelper.SqlParameter("FtsID", obj.FtsID),
                    SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                );

            return obj;
        }


        public List<FrzMaturationTunnelPalletReEntryCE> FrzMaturationTunnelPalletReEntry_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationTunnelPalletReEntry_L"
                );

            List<FrzMaturationTunnelPalletReEntryCE> list = ObjContext.Translate<FrzMaturationTunnelPalletReEntryCE>(reader).ToList();
            return list;
        }
        #endregion

        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPallet_EditWeight(FrzMaturationTunnelPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzMaturationTunnelPallet_EditWeight"
                , SqlHelper.SqlParameter("MtpID", obj.MtpID)
                , SqlHelper.SqlParameter("MtpWeight", obj.MtpWeight)
                , SqlHelper.SqlParameter("EditMtpWeight", obj.EditMtpWeight)
            );

            return ObjContext.Translate<FrzMaturationTunnelPalletCE>(reader).ToList();
        }

        #region maduration - List Cantidad de Kilos por Lote
        public List<FrzMadurationKG_L> FrzMadurationKG_L(FrzMaturationTunnelPalletFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzMadurationKG_L"
                , SqlHelper.SqlParameter("ViewTotal", obj.ViewTotal)
                , SqlHelper.SqlParameter("cDateInitialCal", obj.cDateInitialCal)
                , SqlHelper.SqlParameter("cDateFinCal", obj.cDateFinCal)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TrnIDCal", obj.TrnIDCal)
            );

            return ObjContext.Translate<FrzMadurationKG_L>(reader).ToList();
        }
        #endregion

        #region Asignar Datos en grupo a pallets en tunel
        public void MaturationTunnelPallet_BeginProcessGroup(FrzMaturationTunnelPalletCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzMaturationTunnelPallet_BeginProcessGroup",
                    SqlHelper.SqlParameter("@MtpTemperatureBegin", obj.MtpTemperatureBegin),
                    SqlHelper.SqlParameter("@MtpEthyleneHour", obj.MtpEthyleneHour),
                    SqlHelper.SqlParameter("@TcaID", obj.TcaID),
                    SqlHelper.SqlParameter("@UsrUpdateID", obj.UsrUpdateID),
                    SqlHelper.SqlParameter("@xFlag", obj.xFlag),
                    SqlHelper.SqlParameter("@MtpWeek", obj.MtpWeek),
                    SqlHelper.SqlParameter("@MtpBatch", obj.MtpBatch)
                );
        }
        #endregion

        #region Obtener todos los Parihuelas dentro de californianos
        public List<FrzMaturationCalifornianPalletCE> FrzMaturationCalifornianPallet_L(FrzMaturationCalifornianPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationCalifornianPallet_L",
                    SqlHelper.SqlParameter("ClfID", obj.ClfID),
                    SqlHelper.SqlParameter("LlpCorrelative", obj.LlpCorrelative),
                    SqlHelper.SqlParameter("TypeFrozenCategory", obj.TypeFrozenCategory),
                    SqlHelper.SqlParameter("TypeSelectionFrozen", obj.TypeSelectionFrozen),
                    SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop),
                    SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive),
                    SqlHelper.SqlParameter("VrtID", obj.VrtID),
                    SqlHelper.SqlParameter("CustomerGroup", obj.CustomerGroup)

                );

            List<FrzMaturationCalifornianPalletCE> list = ObjContext.Translate<FrzMaturationCalifornianPalletCE>(reader).ToList();

            return list;
        }

        #endregion

        #region Pallet Tunnel mode Table
        public List<FrzMaturationTunnelPalletCE> FrzMaturationTunnelPalletTable_L(FrzMaturationTunnelPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationTunnelPalletTable_L"
                    , SqlHelper.SqlParameter("TypeCustomerGroup", obj.TypeCustomerGroup)
                );

            List<FrzMaturationTunnelPalletCE> list = ObjContext.Translate<FrzMaturationTunnelPalletCE>(reader).ToList();

            return list;
        }
        public List<FrzMaturationAmbientPalletCE> FrzMaturationAmbientPalletTable_L(FrzMaturationAmbientPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationAmbientPalletTable_L"
                , SqlHelper.SqlParameter("TypeCustomerGroup", obj.TypeCustomerGroup)
                );

            List<FrzMaturationAmbientPalletCE> list = ObjContext.Translate<FrzMaturationAmbientPalletCE>(reader).ToList();

            return list;
        }
        public List<FrzMaturationCalifornianPalletCE> FrzMaturationCalifornianPalletTable_L(FrzMaturationCalifornianPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationAmbientPalletTable_L"
                , SqlHelper.SqlParameter("TypeCustomerGroup", obj.TypeCustomerGroup)
                );

            List<FrzMaturationCalifornianPalletCE> list = ObjContext.Translate<FrzMaturationCalifornianPalletCE>(reader).ToList();

            return list;
        }
        public List<FrzMaturationChamberPalletCE> FrzMaturationChamberPalletTable_L(FrzMaturationChamberPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationChamberPalletTable_L"
                , SqlHelper.SqlParameter("TypeCustomerGroup", obj.TypeCustomerGroup)
                );

            List<FrzMaturationChamberPalletCE> list = ObjContext.Translate<FrzMaturationChamberPalletCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Obtener todos los Parihuelas dentro de ambiente
        public List<FrzMaturationAmbientPalletCE> FrzMaturationAmbientPallet_L(FrzMaturationAmbientPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationAmbientPallet_L",
                    SqlHelper.SqlParameter("MamID", obj.MamID),
                    SqlHelper.SqlParameter("LlpCorrelative", obj.LlpCorrelative),
                    SqlHelper.SqlParameter("TypeFrozenCategory", obj.TypeFrozenCategory),
                    SqlHelper.SqlParameter("TypeSelectionFrozen", obj.TypeSelectionFrozen),
                    SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop),
                    SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive),
                    SqlHelper.SqlParameter("VrtID", obj.VrtID),
                    SqlHelper.SqlParameter("CustomerGroup", obj.CustomerGroup)
                );

            List<FrzMaturationAmbientPalletCE> list = ObjContext.Translate<FrzMaturationAmbientPalletCE>(reader).ToList();

            return list;
        }

        #endregion

        #region Cambiar la Hora de ingreso a maduracion
        public bool FrzMaturationPallet_changeHour(FrzMaturationPalletChangeHourCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                  this,
                  "FrzMaturationPallet_changeHour",
                  SqlHelper.SqlParameter("Id", obj.Id),
                  SqlHelper.SqlParameter("Hour", obj.Hour),
                  SqlHelper.SqlParameter("TypeStr", obj.Type),
                  SqlHelper.SqlParameter("DateChange", obj.DateChange)
              );
            return true;
        }
        #endregion

        #region Buscar si el pallet ya esta ingresado
        public int FrzMaturationPallet_VerificarEntry(FrzMaturationPalletVerifyEntryFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzMaturationPallet_VerificarEntry",
                    SqlHelper.SqlParameter("Origin", obj.Origin),
                    SqlHelper.SqlParameter("LlpID", obj.LlpID)
                );

            int count = ObjContext.Translate<int>(reader).FirstOrDefault();

            return count;
        }
        #endregion


        public int FrzMaturationPallet_changeGroup(int TypeCustomerGroup, int flag, int id)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzMaturationPallet_changeGroup"
                    , SqlHelper.SqlParameter("flag", flag)
                    , SqlHelper.SqlParameter("id", id)
                    , SqlHelper.SqlParameter("TypeCustomerGroup", TypeCustomerGroup)
                );


            return 0;
        }
    }
}
