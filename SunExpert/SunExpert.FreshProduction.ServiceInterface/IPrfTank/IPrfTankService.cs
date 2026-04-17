using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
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

        #region Tank - Save
        PrfTank PrfTank_Save(PrfTank obj);
        #endregion
    }
}
