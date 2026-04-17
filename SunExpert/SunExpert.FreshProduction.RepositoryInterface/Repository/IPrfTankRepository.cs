using Sunexpert.FreshProduction.Domain;
using System.Collections.Generic;

namespace Sunexpert.FreshProduction.RepositoryInterface.Repository
{
    public partial interface IFreshProductionRepository
    {
        #region Tank - Lista de Canastillas formadas
        List<PrfTankLayetteCE> PrfTankLayette_S(PrfTankFilter obj);
        #endregion

        #region Tank - Listar todos los tanques
        List<PrfTankCE> PrfTank_L(string typeDestinyName);
        #endregion

        #region Tank - listar todas las canastillas asignadas a un tanque
        List<PrfTankDetailCE> PrfTankDetail_S(int TnkID);
        #endregion
    }
}
