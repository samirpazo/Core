using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;


namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region Paginacion
        public DataTableAdapter HmnBiometricEquipment_P(DataTableRequest dt)
        {
            HmnBiometricEquipmentFilter filter = dt.GetFilter<HmnBiometricEquipmentFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnBiometricEquipment_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)

                    //, SqlHelper.SqlParameter("BieEquipment", filter.BieEquipment)
                    , SqlHelper.SqlParameter("BieIp", filter.BieIp)
                    , SqlHelper.SqlParameter("BieModel", filter.BieModel)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnBiometricEquipmentCE> list = ObjContext.Translate<HmnBiometricEquipmentCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        #region Listar
        public List<HmnBiometricEquipment> HmnBiometricEquipment_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnBiometricEquipment_L");
            List<HmnBiometricEquipment> list = ObjContext.Translate<HmnBiometricEquipment>(reader).ToList();
            return list;
        }
        #endregion
        #region Listar biometricos por trabajador
        public List<HmnBiometricEquipment> HmnBiometricEquipment_BiometricForWkr(int WkrID)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnBiometricEquipment_BiometricForWkr"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                );
            List<HmnBiometricEquipment> list = ObjContext.Translate<HmnBiometricEquipment>(reader).ToList();
            return list;
        }
        #endregion

        #region ObtenerConexion
        public HmnBiometricEquipment HmnBiometricEquipment_UrsConnect(int usrConnect)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnBiometricEquipment_UrsConnect", SqlHelper.SqlParameter("UsrConnect", usrConnect));
            HmnBiometricEquipment obj = ObjContext.Translate<HmnBiometricEquipment>(reader).FirstOrDefault();
            return obj;
        }
        #endregion
    }
}
