using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfLayetteIncidenceByPagination(DataTableRequest dt)
        {
            PrfIncidenceCE usr = dt.GetFilter<PrfIncidenceCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfLayetteIncidenceCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeIncidence", usr.TypeIncidence)
                 , SqlHelper.SqlParameter("cDateInitial", usr.cDateInitial)
                  , SqlHelper.SqlParameter("cDateFin", usr.cDateFin)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfIncidenceCE> list = ObjContext.Translate<PrfIncidenceCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        #region Incidence - Listar Canastillas para Incidencia
        public List<PrfLayetteIncidenceCE> Layette_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                            "PrfLayette_List"
                         );
            List<PrfLayetteIncidenceCE> list = ObjContext.Translate<PrfLayetteIncidenceCE>(reader).ToList();
            return list;
        }
        #endregion

        public List<PrfLotProductionFilterCE> LotProduction_List(int status, int LayID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfLotProductionbyLayette_List"
                 , SqlHelper.SqlParameter("status", status)
                  , SqlHelper.SqlParameter("layid", LayID));
            List<PrfLotProductionFilterCE> list = ObjContext.Translate<PrfLotProductionFilterCE>(reader).ToList();
            return list;
        }
    }
}
