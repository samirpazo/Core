using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public DataTableAdapter HmnDistributionControl_P(DataTableRequest dt)
        {

            HmnDistributionControlFilter filter = dt.GetFilter<HmnDistributionControlFilter>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnDistributionControl_P"
                , SqlHelper.SqlParameter("Length"           , dt.length)
                , SqlHelper.SqlParameter("Start"            , dt.start)
                , SqlHelper.SqlParameter("Column"           , dt.orderColumn)
                , SqlHelper.SqlParameter("Dir"              , dt.orderDir)
                , SqlHelper.SqlParameter("Search"           , dt.searchText)
                , SqlHelper.SqlParameter("DscHourQuantity"  , filter.DscHourQuantity)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnDistributionControlCE> list = ObjContext.Translate<HmnDistributionControlCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<HmnWorketActiveCE> HmnDistributionControl_L(HmnDistributionControlFilter dt)
        {

            //HmnDistributionControlFilter filter = dt.GetFilter<HmnDistributionControlFilter>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorketsActiveDisCon"               
                , SqlHelper.SqlParameter("AreID", dt.AreID)
            );

            //int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            //reader.NextResult();

            List<HmnWorketActiveCE> list = ObjContext.Translate<HmnWorketActiveCE>(reader).ToList();

            //DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return list;
        }
    }
}
