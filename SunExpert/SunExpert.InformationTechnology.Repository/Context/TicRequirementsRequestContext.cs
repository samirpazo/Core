using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Paginacion
        public DataTableAdapter TicRequirementsRequest_P(DataTableRequest dt)
        {
            TicRequirementsRequestFilter filter = dt.GetFilter<TicRequirementsRequestFilter>(); 

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "TicRequirementsRequest_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                    , SqlHelper.SqlParameter("DescriptionRequirement", filter.DescriptionRequirement)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicRequirementsRequestCE> list = ObjContext.Translate<TicRequirementsRequestCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        public List<TicTaskProjectCE> TicTaskProjec(string search)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenGenericTaskProjec"
                , SqlHelper.SqlParameter("Description", search)
            );
            List<TicTaskProjectCE> list = ObjContext.Translate<TicTaskProjectCE>(reader).ToList();
            return list;

        }


    }
}
