using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;

namespace SunExpert.HumanResource.ServiceInterface
{
    public partial interface IHumanResourceService
    {
        #region Paginacion
        DataTableAdapter HmnBiometricEquipment_P(DataTableRequest obj);
        #endregion

        #region Guardar
        HmnBiometricEquipment HmnBiometricEquipment_Save(HmnBiometricEquipment obj);
        #endregion

        #region Listar
        List<HmnBiometricEquipment> HmnBiometricEquipment_L();
        List<HmnBiometricEquipment> HmnBiometricEquipment_BiometricForWkr(int WkrID);
        #endregion

        #region Obtener Conexion
        HmnBiometricEquipment HmnBiometricEquipment_UrsConnect(int usrConnect);
        #endregion
    }
}
