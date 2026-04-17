using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {
        #region Save
        PrfAssignCaliberPerson PrfAssignCaliberPerson_Save(PrfAssignCaliberPerson obj);
        #endregion

        #region Cargar Permisos por Usuario
        List<PrfAssignCaliberPersonPermissionsCE> PrfAssignCaliberPersontPermissions_S(int PrsID, int VrtID);
        #endregion
    }
}
