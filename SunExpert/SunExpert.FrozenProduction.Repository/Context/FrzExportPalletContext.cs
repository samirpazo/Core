using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public DataTableAdapter FrzExportPallet_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzExportPallet_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzExportPalletCE> list = ObjContext.Translate<FrzExportPalletCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzProcessPalletCE> FrzProcessPallet_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzProcessRegistrationDetail_ProcessPallet"
                );

            List<FrzProcessPalletCE> list = ObjContext.Translate<FrzProcessPalletCE>(reader).ToList();

            return list;
        }


        public List<FrzExportPalletCE> FrzExportPalletKG_L(FrzExportPalletFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzExportPalletKG_L"
                , SqlHelper.SqlParameter("ViewTotal", obj.ViewTotal)
                , SqlHelper.SqlParameter("cDateInitialPack", obj.cDateInitialPack)
                , SqlHelper.SqlParameter("cDateFinPack", obj.cDateFinPack)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TrnIDPack", obj.TrnIDPack)
            );

            return ObjContext.Translate<FrzExportPalletCE>(reader).ToList();
        }


        public List<FrzExportPalletAvailableKGCE> FrzExportPalletAvailableKG_L(FrzExportPalletFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzPalletProcessAvailableKG_L"
                , SqlHelper.SqlParameter("ViewTotal", obj.ViewTotal)
                , SqlHelper.SqlParameter("cDateInitialCal", obj.cDateInitialCal)
                , SqlHelper.SqlParameter("cDateFinCal", obj.cDateFinCal)
                , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                , SqlHelper.SqlParameter("TrnIDCal", obj.TrnIDCal)
            );

            return ObjContext.Translate<FrzExportPalletAvailableKGCE>(reader).ToList();
        }
    }
}
