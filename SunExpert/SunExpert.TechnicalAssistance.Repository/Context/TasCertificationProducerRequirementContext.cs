using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasCertificationProducerRequirement_P(DataTableRequest dt)
        {
            TasCertificationProducerRequirementCE tiomd = dt.GetFilter<TasCertificationProducerRequirementCE>();

            var reader = SqlHelper.ExecuteDataReader(this,
                "TasCertificationProducerRequirementCE_P",
                SqlHelper.SqlParameter("Length", dt.length),
                SqlHelper.SqlParameter("Start", dt.start),
                SqlHelper.SqlParameter("Column", dt.orderColumn),
                SqlHelper.SqlParameter("Dir", dt.orderDir),
                SqlHelper.SqlParameter("Search", dt.searchText),
                SqlHelper.SqlParameter("CpID", tiomd.CpID)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasCertificationProducerRequirementCE> list = ObjContext.Translate<TasCertificationProducerRequirementCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

        public List<TasCertificationProducerRequirementCE> TasCertificationProducerRequirement_List(int CpID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasCertificationProducerRequirementCE_List",
                SqlHelper.SqlParameter("@CpID", CpID)
                );

            List<TasCertificationProducerRequirementCE> list = ObjContext.Translate<TasCertificationProducerRequirementCE>(reader).ToList();

            return list;
        }



    }
}
