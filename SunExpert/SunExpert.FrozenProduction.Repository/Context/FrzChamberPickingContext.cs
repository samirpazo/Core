using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        public FrzChamberPrePackingCE FrzChamberPicking_GetDetailList(FrzChamberPrePackingCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberPicking_GetDetail"
                , SqlHelper.SqlParameter("CppID", obj.CppID)
                );

            List<FrzChamberIncomePalletDetailCE> details = ObjContext.Translate<FrzChamberIncomePalletDetailCE>(reader).ToList();

            obj.ListIncomeDetails = details;

            return obj;
        }

        public List<FrzChamberIncomePalletDetailCE> FrzChamberPicking_GetDispatched(FrzChamberIncomePalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberIncomePallet_GetDispatched"
                , SqlHelper.SqlParameter("CipDateBegin", obj.CipDateBegin)
                , SqlHelper.SqlParameter("CipDateEnd", obj.CipDateEnd)
                , SqlHelper.SqlParameter("TypeCut", obj.TypeCut)
                , SqlHelper.SqlParameter("TypePacking", obj.TypePacking)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                , SqlHelper.SqlParameter("CumID", obj.CumID)
                );

            List<FrzChamberIncomePalletDetailCE> details = ObjContext.Translate<FrzChamberIncomePalletDetailCE>(reader).ToList();

            return details;
        }
    }
}
