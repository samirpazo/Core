using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.Domain.Filter;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using System.Collections.Generic;
using System.Linq;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfOrdersProjection_P(DataTableRequest dt)
        {
            PrfOrdersProjectionFilter obj = dt.GetFilter<PrfOrdersProjectionFilter>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "TasOrderProjection_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("StatusCertificate", obj.StatusCertificate)
                , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                , SqlHelper.SqlParameter("EndDate", obj.EndDate)
            );

            int rp = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfReceptionFreshOrdersCE> list = ObjContext.Translate<PrfReceptionFreshOrdersCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rp);

            return dta;
        }
        public PrfReceptionFreshGetCertificateCE PrfOrdersProjection_getCertificate(PrfGetCertificateFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                    , "TasOrderProjection_VerifyCertificates"
                    , SqlHelper.SqlParameter("PrdID", obj.PrdID)
                );
            return ObjContext.Translate<PrfReceptionFreshGetCertificateCE>(reader).FirstOrDefault();
        }
    }
}
