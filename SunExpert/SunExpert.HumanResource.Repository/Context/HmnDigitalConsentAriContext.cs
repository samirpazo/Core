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
        public List<HmnDigitalConsentAriCE> HmnDigitalConsentAri_L(HmnDigitalConsentAriFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnDigitalConsentAri_L"
                    , SqlHelper.SqlParameter("BeginDate", obj.BeginDate)
                    , SqlHelper.SqlParameter("EndDate", obj.EndDate)
                    , SqlHelper.SqlParameter("Search", obj.Search)
                    , SqlHelper.SqlParameter("AreID", obj.AreID)
                );

            List<HmnDigitalConsentAriCE> list = ObjContext.Translate<HmnDigitalConsentAriCE>(reader).ToList();

            return list;
        }
    }
}



