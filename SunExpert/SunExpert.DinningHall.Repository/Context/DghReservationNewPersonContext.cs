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
        public List<DghReservationNewPerson> DghReservationNewPerson_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
            "DghReservationNewPerson_L"
            //,SqlHelper.SqlParameter("", )
               );

            List<DghReservationNewPerson> list = ObjContext.Translate<DghReservationNewPerson>(reader).ToList();

            return list;
        }

        public DataTableAdapter DghReservationNewPerson_P(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "DghReservationNewPerson_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<DghReservationNewPersonCE> list = ObjContext.Translate<DghReservationNewPersonCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }
    }
}
