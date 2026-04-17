using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public List<PrfSupplyingCE> PrfSupplying_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfSupplying_L"
                );

            List<PrfSupplyingCE> list = ObjContext.Translate<PrfSupplyingCE>(reader).ToList();

            return list;
        }


        #region Supplying - Listar Parihuelas pendientes por abastecer
        public List<PrfSupplyingEarringCE> PrfSupplyingEarring_L(PrfSupplyingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfSupplyingEarring_L"
                    , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                    , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                    , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                );

            List<PrfSupplyingEarringCE> list = ObjContext.Translate<PrfSupplyingEarringCE>(reader).ToList();

            return list;
        }

        #endregion


        public List<PrfSupplyingEarringCE> PrfSupplyingEarringDetail_L(PrfSupplyingFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfSupplyingEarringDetail_L"
                    , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                    , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                    , SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)
                    , SqlHelper.SqlParameter("Search", obj.Search)
                );

            List<PrfSupplyingEarringCE> list = ObjContext.Translate<PrfSupplyingEarringCE>(reader).ToList();

            return list;
        }
    }
}
