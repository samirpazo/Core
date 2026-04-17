using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Logistics.Domain.Customize;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        public List<PurchasingManagerCE> LgsPurchasingManager_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsPurchasingManager_L"
           );

            return ObjContext.Translate<PurchasingManagerCE>(reader).ToList();
        }

        public List<TypePurchaseCE> LgsTypePurchase_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsTypePurchase_L"
           );

            return ObjContext.Translate<TypePurchaseCE>(reader).ToList();
        }
        public List<OperationClassPurchaseCE> LgsOperationClassPurchase_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "LgsOperationClassPurchase_L"
           );

            return ObjContext.Translate<OperationClassPurchaseCE>(reader).ToList();
        }

    }
}
