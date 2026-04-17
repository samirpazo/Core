using System;
using System.Collections.Generic;
using System.Data;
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
        public DataTable HmnVacationsReportManagement_P(HmnVacationsReportManagementFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnVacationsReportManagement_P"
                    , SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber)
                    , SqlHelper.SqlParameter("AreID", obj.AreID)
                    , SqlHelper.SqlParameter("Status", obj.Status)
                );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
    }
}
