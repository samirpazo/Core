using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzChamberCustomerBrand_P(DataTableRequest dt)
        {
            FrzChamberCustomerBrandCE usr = dt.GetFilter<FrzChamberCustomerBrandCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzChamberCustomerBrand_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzChamberCustomerBrandCE> list = ObjContext.Translate<FrzChamberCustomerBrandCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzChamberCustomerBrandCE> FrzChamberCustomerBrand_L(FrzChamberCustomerBrandCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzChamberCustomerBrand_L"
               /* , SqlHelper.SqlParameter("CrpID", obj.CrpID)*/
               );

            return ObjContext.Translate<FrzChamberCustomerBrandCE>(reader).ToList();
        }

        public List<FrzChamberCustomerBrandCE> ListClientBrans(int cumID, string search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzCustomersBrands_List",
                SqlHelper.SqlParameter("cumID", cumID),
                    SqlHelper.SqlParameter("Search", search));

            List<FrzChamberCustomerBrandCE> list = ObjContext.Translate<FrzChamberCustomerBrandCE>(reader).ToList();

            return list;
        }

    }
}
