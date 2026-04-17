using System.Collections.Generic;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{
    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {
        List<TasFarmLotCE> FarmLotCV_List(int Fundo);

        #region Actualizar lotes aprobados
        void TasFarmLotApproved_I(TasFarmLotCE obj);
        #endregion

        void TasFarmLot_UpdateMassiveSP(TasFarmLotCE obj);
    }
}
