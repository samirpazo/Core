using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        public DataTableAdapter TasCertificationProducer_P(DataTableRequest dt)
        {
            TasCertificationProducerCE tcp = dt.GetFilter<TasCertificationProducerCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "TasCertificationProducerCE_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("CsID", tcp.CsID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasCertificationProducerCE> list = ObjContext.Translate<TasCertificationProducerCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

    }
}
