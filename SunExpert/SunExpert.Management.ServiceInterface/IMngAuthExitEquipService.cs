using System.Collections.Generic;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;
using SunExpert.Management.Domain.Customize;

namespace SunExpert.Management.ServiceInterface
{
    public partial interface IManagementService
    {
        DataTableAdapter MngAuthExitEquip_P(DataTableRequest dt);
        #region Guardar
        MngAuthorizedExitEquipment MngAuthExitEquip_Save(MngAuthorizedExitEquipment obj);
        #endregion
        List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_List(MngAuthorizedExitEquipmentCE obj);
        List<MngAuthorizedExitEquipmentCE> MngAuthExitEquip_ListPDF(MngAuthorizedExitEquipmentCE obj);

    }
}
