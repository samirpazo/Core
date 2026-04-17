using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Entity;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {

        #region Cargar Permisos por Usuario 
        public List<PrfAssignCaliberPersonPermissionsCE> PrfAssignCaliberPersontPermissions_S(int PrsID, int VrtID)
        {
            return _DbContext.PrfAssignCaliberPersontPermissions_S(PrsID, VrtID);
        }
        #endregion
    }
}
