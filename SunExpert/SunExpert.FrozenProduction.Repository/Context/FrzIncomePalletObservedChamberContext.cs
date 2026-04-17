using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public int FrzIncomePalletObservedChamber_I(FrzIncomePalletObservedChamberCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzIncomePalletObservedChamber_I"
                    , SqlHelper.SqlParameter("PalletGroupID", obj.PalletGroupID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("TypeObservation", obj.TypeObservation)
                    , SqlHelper.SqlParameter("PocObservation", obj.PocObservation)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("CipID", obj.CipID)
                    , SqlHelper.SqlParameter("CidID", obj.CidID)
                    , SqlHelper.SqlParameter("TypeGroup", obj.TypeGroup)
                    , SqlHelper.SqlParameter("TypeSubGroup", obj.TypeSubGroup)
                );
            return 0;
        }

        public DataTableAdapter FrzIncomePalletObservedChamber_P(DataTableRequest dt)
        {
            FrzIncomePalletObservedChamberCE abb = dt.GetFilter<FrzIncomePalletObservedChamberCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzIncomePalletObservedChamber_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("DateBegin", abb.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", abb.DateEnd));

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzIncomePalletObservedChamberCE> list = ObjContext.Translate<FrzIncomePalletObservedChamberCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public int FrzIncomePalletObservedChamber_U(FrzIncomePalletObservedChamberCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzIncomePalletObservedChamber_U"
                    , SqlHelper.SqlParameter("PocID", obj.PocID)
                    , SqlHelper.SqlParameter("CipID", obj.CipID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                    , SqlHelper.SqlParameter("PalletGroupIDParent", obj.PalletGroupIDParent)
                    , SqlHelper.SqlParameter("CidID", obj.CidID)
                );
            return 0;
        }
        public FrzIncomePalletObservedChamberCE FrzIncomePalletObservedChamber_Edit(FrzIncomePalletObservedChamberCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzIncomePalletObservedChamber_Edit"
                , SqlHelper.SqlParameter("PocID", obj.PocID)
                , SqlHelper.SqlParameter("CipID", obj.CipID)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                , SqlHelper.SqlParameter("PalletGroupIDParent", obj.PalletGroupIDParent)
                , SqlHelper.SqlParameter("PocObservation", obj.PocObservation)
               );

            return ObjContext.Translate<FrzIncomePalletObservedChamberCE>(reader).FirstOrDefault();
        }






    }
}
