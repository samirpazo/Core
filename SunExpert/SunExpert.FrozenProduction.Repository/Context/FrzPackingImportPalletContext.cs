using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzPackingImportPallet_P(DataTableRequest dt)
        {
            FrzPackingImportPalletFilter usr = dt.GetFilter<FrzPackingImportPalletFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingImportPallet_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("PalShipmentNumber", usr.PalShipmentNumber)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzPackingImportPalletCE> list = ObjContext.Translate<FrzPackingImportPalletCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzPackingImportPalletCE> FrzPackingImportPallet_L(FrzPackingImportPalletCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzPackingImportPallet_L",
                SqlHelper.SqlParameter("PalIDs", dt.PalIDs)
            );

            List<FrzPackingImportPalletCE> list = ObjContext.Translate<FrzPackingImportPalletCE>(reader).ToList();

            return list;
        }

        public List<FrzPackingImportPalletHeaderCE> FrzPackingImportPalletHeader_L(FrzPackingImportPalletHeaderCE dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "FrzPackingImportPalletHeader_L",
                SqlHelper.SqlParameter("PalShipmentNumber", dt.PalShipmentNumber)
            );

            List<FrzPackingImportPalletHeaderCE> list = ObjContext.Translate<FrzPackingImportPalletHeaderCE>(reader).ToList();

            return list;
        }
    }
}
