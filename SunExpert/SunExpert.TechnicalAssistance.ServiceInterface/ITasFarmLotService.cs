//using SunExpert.Security.Domain;
using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {
        List<TasFarmLotCE> FarmLotCV_List(int Fundo);

        #region Actualizar lotes aprobados
        void TasFarmLotApproved_I(TasFarmLotCE obj);
        #endregion

        void TasFarmLot_UpdateMassive(List<TasFarmLotCE> obj);

    }
}
