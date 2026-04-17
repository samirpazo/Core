using Sunexpert.FreshProduction.Domain.Entity;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {

        #region Cargar Permisos por Usuario
        List<PrfAssignCaliberPersonPermissionsCE> PrfAssignCaliberPersontPermissions_S(int PrsID, int VrtID);
        #endregion
    }
}
