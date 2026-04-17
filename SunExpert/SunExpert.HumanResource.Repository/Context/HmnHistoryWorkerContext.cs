using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnHistoryWorkerCE> HmnHistoryWorker_P(HmnHistoryWorkerFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnHistoryWorker_P"
                    , SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber)
                );

            List<HmnHistoryWorkerCE> list = ObjContext.Translate<HmnHistoryWorkerCE>(reader).ToList();

            return list;
        }
    }
}
