using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzCoolingChamber_P(DataTableRequest dt)
        {
            FrzCoolingChamberCE usr = dt.GetFilter<FrzCoolingChamberCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzCoolingChamber_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<FrzCoolingChamberCE> list = ObjContext.Translate<FrzCoolingChamberCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public List<FrzCoolingChamberCE> FrzCoolingChamber_L(FrzCoolingChamberFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzCoolingChamber_L",
                    SqlHelper.SqlParameter("CchID", obj.CchID),
                    SqlHelper.SqlParameter("Search", obj.Search)
                );

            List<FrzCoolingChamberCE> list = ObjContext.Translate<FrzCoolingChamberCE>(reader).ToList();

            return list;
        }


    }
}
