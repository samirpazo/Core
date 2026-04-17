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
        public DataTableAdapter MngMealTypeDetailList(MealTypeDetail dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "DghMealTypeDetailCE_P"
                  , SqlHelper.SqlParameter("MltID", dtr.MltID)
                );
            List<MealTypeDetailCE> list = ObjContext.Translate<MealTypeDetailCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(1, list, 1);
            return dta;
        }
    }
}
