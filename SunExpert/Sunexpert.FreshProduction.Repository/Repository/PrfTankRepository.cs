using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {
        #region Tank - Lista de Canastillas formadas
        public List<PrfTankLayetteCE> PrfTankLayette_S(PrfTankFilter obj)
        {
            return _DbContext.PrfTankLayette_S(obj);
        }
        #endregion

        #region Tank - Listar todas los tanques
        public List<PrfTankCE> PrfTank_L(string typeDestinyName)
        {
            return _DbContext.PrfTank_L(typeDestinyName);
        }

        #endregion

        #region Tank - listar todas las canastillas asignadas a un tanque
        public List<PrfTankDetailCE> PrfTankDetail_S(int TnkID)
        {
            return _DbContext.PrfTankDetail_S(TnkID);
        }
        #endregion
    }
}
