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



        #region Assignement Vehicle - Driver - Listar vehiculos segun configuracion
        public List<TasAssignementVehicleCE> TasAssignementDriverVehicle_L()
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAssignementDriverVehicle_L"
            );
            List<TasAssignementVehicleCE> list = ObjContext.Translate<TasAssignementVehicleCE>(reader).ToList();
            return list;

        }
        #endregion











        public DataTableAdapter TasAssistementDriverVehicle_P(DataTableRequest dt)
        {
            TasAssistementDriverVehicleCE tadv = dt.GetFilter<TasAssistementDriverVehicleCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "TasAssistementDriverVehicleCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TasAssistementDriverVehicleCE> list = ObjContext.Translate<TasAssistementDriverVehicleCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public TasAssistementDriverVehicleCE TasAssistementDriverVehicleByCarrier_S(string dni)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAssistementDriverVehicle_S",
                SqlHelper.SqlParameter("@dni", dni)
                );

            TasAssistementDriverVehicleCE adv = ObjContext.Translate<TasAssistementDriverVehicleCE>(reader).FirstOrDefault();

            return adv;
        }
        public List<TasAssistementDriverVehicleCE> listVehicle(TasVehicleFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "TasAssistementDriverVehicle_L",
                SqlHelper.SqlParameter("TypeCharge", obj.typeCharge)
                , SqlHelper.SqlParameter("Quantity", obj.Quantity)
                , SqlHelper.SqlParameter("VehPlate", obj.VehPlate)
                );
            List<TasAssistementDriverVehicleCE> list = ObjContext.Translate<TasAssistementDriverVehicleCE>(reader).ToList();
            return list;
        }

    }
}
