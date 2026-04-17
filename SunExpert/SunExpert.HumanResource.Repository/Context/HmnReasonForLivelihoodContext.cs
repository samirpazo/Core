using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnReasonForLivelihood_P(DataTableRequest dt)
        {
            //HmnPreRegisterPersonFilter obj = dt.GetFilter<HmnPreRegisterPersonFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnReasonForLivelihood_P"
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<HmnReasonForLivelihoodCE> list = ObjContext.Translate<HmnReasonForLivelihoodCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<HmnReasonForLivelihoodCE> HmnReasonForLivelihood_L(byte typeAdmonition)
        {
            //HmnPreRegisterPersonFilter obj = dt.GetFilter<HmnPreRegisterPersonFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnReasonForLivelihood_L"
                , SqlHelper.SqlParameter("TypeAdmonition", typeAdmonition)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnReasonForLivelihoodCE> list = ObjContext.Translate<HmnReasonForLivelihoodCE>(reader).ToList();

            return list;
        }
    }
}
