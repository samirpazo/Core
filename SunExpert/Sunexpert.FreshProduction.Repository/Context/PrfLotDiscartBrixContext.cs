using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public PrfLotDiscartBrixCE PrfLotDiscartBrix_L(int RcfID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfLotDiscartBrix_L",
                    SqlHelper.SqlParameter("RcfID", RcfID)
                );

            PrfLotDiscartBrixCE ldb = ObjContext.Translate<PrfLotDiscartBrixCE>(reader).FirstOrDefault();
            reader.NextResult();

            if (ldb != null)
            {
                ldb.PrfLotDiscartBrixDetails = ObjContext.Translate<PrfLotDiscartBrixDetailCE>(reader).ToList();
                reader.NextResult();

                ldb.PrfLotDiscartBrixColors = ObjContext.Translate<PrfLotDiscartBrixColorCE>(reader).ToList();
            }


            return ldb;
        }

    }
}
