using System.Collections.Generic;
using System.Linq;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.DinningHall.Domain.Entity;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Repository
{
    public partial class DinningHallContext
    {
        public DataTableAdapter MngMealRateList(MealRate dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "DghMealRateCE_P"
                 , SqlHelper.SqlParameter("MltID", dtr.MltID)
                );
            List<MealRateCE> list = ObjContext.Translate<MealRateCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(1, list, 1);
            return dta;
        }
    }
}
