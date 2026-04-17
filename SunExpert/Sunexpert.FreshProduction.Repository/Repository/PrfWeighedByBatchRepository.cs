using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionRepository
    {


        #region Weighed By Batch - Cargar Puertas All
        public List<PrfWeighedByBatchDoorCE> PrWeighedByBatchDoorAll_L(PrfWeighedByBatchFilter obj)
        {
            return _DbContext.PrWeighedByBatchDoorAll_L(obj);
        }
        #endregion

        #region Weighed By Batch - Cargar Guia de Cosecha
        public List<PrfWeighedByBatchGuideCE> PrWeighedByBatchGuide_L(PrfWeighedByBatchFilter obj)
        {
            return _DbContext.PrWeighedByBatchGuide_L(obj);
        }
        #endregion

        #region Weighed By Batch - Cargar Puerta
        public List<PrfWeighedByBatchDoorCE> PrWeighedByBatchDoor_L(PrfWeighedByBatchFilter obj)
        {
            return _DbContext.PrWeighedByBatchDoor_L(obj);
        }
        #endregion

        #region Weighed By Batch - Cargar Pesados
        public List<PrfWeighedByBatchCE> PrWeighedByBatch_L(PrfWeighedByBatchFilter obj)
        {
            return _DbContext.PrWeighedByBatch_L(obj);
        }
        #endregion


        public List<PrfWeighedByBatchCE> PrfWeighedByBatch_S(string HvsID)
        {
            return _DbContext.PrfWeighedByBatch_S(HvsID);
        }
    }
}
