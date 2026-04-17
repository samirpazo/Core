using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzExportPalletCustomerCE> FrzExportPalletCustomer_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzExportPalletCustomer_L"
                );

            List<FrzExportPalletCustomerCE> list = ObjContext.Translate<FrzExportPalletCustomerCE>(reader).ToList();

            return list;
        }


        public List<FrzExportPalletCustomerNumberOrderCE> FrzExportPalletCustomer_SearchNumberOrder(string UwoCustomerID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzExportPalletCustomer_SearchNumberOrder",
                    SqlHelper.SqlParameter("UwoCustomerID", UwoCustomerID)
                );

            List<FrzExportPalletCustomerNumberOrderCE> list = ObjContext.Translate<FrzExportPalletCustomerNumberOrderCE>(reader).ToList();

            return list;
        }


    }
}
