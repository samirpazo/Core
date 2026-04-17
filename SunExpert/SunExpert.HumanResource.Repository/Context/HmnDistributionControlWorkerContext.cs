using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.HumanResource.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SunExpert.HumanResource.Domain.Entity;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnDistributionControlWorker_P(DataTableRequest dt)
        {

            HmnDistributionControlFilter filter = dt.GetFilter<HmnDistributionControlFilter>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnDistributionControlWorker_P"
                , SqlHelper.SqlParameter("Length"   , dt.length)
                , SqlHelper.SqlParameter("Start"    , dt.start)
                , SqlHelper.SqlParameter("Column"   , dt.orderColumn)
                , SqlHelper.SqlParameter("Dir"      , dt.orderDir)
                , SqlHelper.SqlParameter("Search"   , dt.searchText)
                , SqlHelper.SqlParameter("AreID"    , filter.AreID)
                , SqlHelper.SqlParameter("DscID"    , filter.DscID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnDistributionControlWorkerCE> list = ObjContext.Translate<HmnDistributionControlWorkerCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
