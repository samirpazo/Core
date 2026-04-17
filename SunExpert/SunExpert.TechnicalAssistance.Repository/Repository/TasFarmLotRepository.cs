using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {
        public List<TasFarmLotCE> FarmLotCV_List(int Fundo)
        {
            return _DbContext.FarmLotCV_List(Fundo);
        }


        #region Actualizar lotes aprobados
        public void TasFarmLotApproved_I(TasFarmLotCE obj)
        {
            _DbContext.TasFarmLotApproved_I(obj);
        }
        #endregion

        public void TasFarmLot_UpdateMassiveSP(TasFarmLotCE obj)
        {
            _DbContext.TasFarmLot_UpdateMassiveSP(obj);
        }
    }
}