using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfCreateLayetteCE> PrfLayette_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfLayette_L"
                );

            List<PrfCreateLayetteCE> list = ObjContext.Translate<PrfCreateLayetteCE>(reader).ToList();

            return list;
        }
        public List<PrfCreateLayetteDetailCE> ListPalett(int LayID)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "PrfCreateLayetteDetail_L",
                SqlHelper.SqlParameter("@LayID", LayID));
            List<PrfCreateLayetteDetailCE> list = ObjContext.Translate<PrfCreateLayetteDetailCE>(reader).ToList();
            return list;

        }
        public DataTableAdapter PrfCreateLayette_P(DataTableRequest dtr)
        {
            PrfCreateLayetteCE usr = dtr.GetFilter<PrfCreateLayetteCE>();
            var reader = SqlHelper.ExecuteDataReader(this, "PrfCreateLayette_CEP",
                SqlHelper.SqlParameter("Length", dtr.length),
                SqlHelper.SqlParameter("Start", dtr.start),
                SqlHelper.SqlParameter("Column", dtr.orderColumn),
                SqlHelper.SqlParameter("Dir", dtr.orderDir),
                SqlHelper.SqlParameter("Search", dtr.searchText)
                //SqlHelper.SqlParameter("MiFiltro",usr.LayID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<PrfCreateLayetteCE> list = ObjContext.Translate<PrfCreateLayetteCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<PrfRowColumnCoolingCE> PrfLayette_getRowColumnCooling()
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfCreateLayette_getNumberFileColumnCooling"
                );

            List<PrfRowColumnCoolingCE> list = ObjContext.Translate<PrfRowColumnCoolingCE>(reader).ToList();

            return list;
        }
    }
}
