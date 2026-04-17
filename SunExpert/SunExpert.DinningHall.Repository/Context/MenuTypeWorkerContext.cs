using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.DinningHall.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace SunExpert.DinningHall.Repository
{
    public partial class DinningHallContext
    {
        public DataTableAdapter MenuTypeWorkerPagination(DataTableRequest dtr)
        {
            MenuTypeWorkerCE obj = dtr.GetFilter<MenuTypeWorkerCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuTypeWorker_P"
               , SqlHelper.SqlParameter("Length", dtr.length)
               , SqlHelper.SqlParameter("Start", dtr.start)
               , SqlHelper.SqlParameter("Column", dtr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dtr.orderDir)
               , SqlHelper.SqlParameter("Search", dtr.searchText)
                       , SqlHelper.SqlParameter("MnwIsFree", obj.MnwIsFree)
           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MenuTypeWorkerCE> list = ObjContext.Translate<MenuTypeWorkerCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }
        public DataTable MenuTypeWorkerReport(DataTableRequest dtr)
        {
            MenuTypeWorkerCE obj = dtr.GetFilter<MenuTypeWorkerCE>();
            var reader = SqlHelper.ExecuteDataReader(this
               , "DhgMenuTypeWorker_Report"
               , SqlHelper.SqlParameter("Length", dtr.length)
               , SqlHelper.SqlParameter("Start", dtr.start)
               , SqlHelper.SqlParameter("Column", dtr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dtr.orderDir)
               , SqlHelper.SqlParameter("Search", dtr.searchText)
                       , SqlHelper.SqlParameter("MnwIsFree", obj.MnwIsFree)
           );
            //List<MenuTypeWorkerCE> list = ObjContext.Translate<MenuTypeWorkerCE>(reader).ToList();
            DataTable dta = new DataTable();
            dta.Load(reader);
            return dta;
        }
        public DataTableAdapter MenuTypeWorkerUnassignedPagination(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "DghMenuTypeWorkerUnassigned_P"
               , SqlHelper.SqlParameter("Length", dtr.length)
               , SqlHelper.SqlParameter("Start", dtr.start)
               , SqlHelper.SqlParameter("Column", dtr.orderColumn)
               , SqlHelper.SqlParameter("Dir", dtr.orderDir)
               , SqlHelper.SqlParameter("Search", dtr.searchText)

           );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();
            List<MngWorkerCE> list = ObjContext.Translate<MngWorkerCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<MngWorkerCE> HmnWorkerCE_L(MngWorkerCE filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnWorkerCE_L"
               , SqlHelper.SqlParameter("AreID", filter.AreID)

            );

            return ObjContext.Translate<MngWorkerCE>(reader).ToList();
        }
    }
}
