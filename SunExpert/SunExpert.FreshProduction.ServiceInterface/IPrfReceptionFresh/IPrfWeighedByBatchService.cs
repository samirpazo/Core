using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;

namespace SunExpert.FreshProduction.ServiceInterface
{
    public partial interface IFreshProductionService
    {


        List<PrfWeighedByBatchCE> PrfWeighedByBatch_S(string HvsID);

        #region Weighed By Batch - Cargar Puertas All
        List<PrfWeighedByBatchDoorCE> PrWeighedByBatchDoorAll_L(PrfWeighedByBatchFilter obj);
        #endregion

        #region Weighed By Batch - Cargar Guia de Cosecha
        List<PrfWeighedByBatchGuideCE> PrWeighedByBatchGuide_L(PrfWeighedByBatchFilter obj);
        #endregion

        #region Weighed By Batch - Cargar Puerta
        List<PrfWeighedByBatchDoorCE> PrWeighedByBatchDoor_L(PrfWeighedByBatchFilter obj);
        #endregion

        #region Weighed By Batch - Cargar Pesados
        List<PrfWeighedByBatchCE> PrWeighedByBatch_L(PrfWeighedByBatchFilter obj);
        #endregion

        #region Weighed By Batch - Grabar Pesado
        PrfWeighedByBatch PrfWeighedByBatch_Save(PrfWeighedByBatch obj);
        #endregion
    }
}
