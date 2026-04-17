using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Entity;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        #region Cargar Permisos por Usuario 
        public List<PrfAssignCaliberPersonPermissionsCE> PrfAssignCaliberPersontPermissions_S(int PrsID, int VrtID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfAssignCaliberxPerson_S"
                , SqlHelper.SqlParameter("PrsID", PrsID)
                , SqlHelper.SqlParameter("VrtID", VrtID)
            );

            return ObjContext.Translate<PrfAssignCaliberPersonPermissionsCE>(reader).ToList();
        }
        #endregion
    }
}
