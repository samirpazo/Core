using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public HmnQRGeneratorCE HmnQRGenerator_L(HmnQRGeneratorFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnQRGenerator_L"
                    , SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber)
                );

            HmnQRGeneratorCE result = ObjContext.Translate<HmnQRGeneratorCE>(reader).FirstOrDefault();

            return result;
        }
    }
}



