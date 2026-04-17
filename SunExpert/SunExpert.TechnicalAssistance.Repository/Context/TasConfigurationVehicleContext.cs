using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {


        #region Config Vehicle - Listar todos los vehiculos tipo camion
        public List<TasVehicleCE> TasConfigurationVehicle_L()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasConfigurationVehicle_L"
            );
            List<TasVehicleCE> list = ObjContext.Translate<TasVehicleCE>(reader).ToList();
            return list;

        }
        #endregion


        public DataTableAdapter ConfigurationVehicle_P(DataTableRequest dt)
        {
            TasConfigurationVehicleCE usr = dt.GetFilter<TasConfigurationVehicleCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "TasConfigurationVehicle_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                //, SqlHelper.SqlParameter("CfvID", usr.CfvID)
                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasConfigurationVehicleCE> list = ObjContext.Translate<TasConfigurationVehicleCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
    }
}
