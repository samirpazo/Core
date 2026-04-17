using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        #region Assign License Vehicle - Paginated
        public DataTableAdapter TasAssignLicenseVehicle_P(DataTableRequest dt)
        {

            //TasProgrammingStorageFilter obj = dt.GetFilter<TasProgrammingStorageFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAssignLicenseVehicle_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasAssignLicenseVehicleCE> list = ObjContext.Translate<TasAssignLicenseVehicleCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion
    }
}
