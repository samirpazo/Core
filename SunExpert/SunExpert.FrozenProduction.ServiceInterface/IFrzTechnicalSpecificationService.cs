using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.ServiceInterface
{
    public partial interface IFrozenProductionService
    {
        #region Actualizar los parametros de especificaciones tecnicas
        FrzTechnicalSpecificationCE FrzTechnicalSpecification_save(FrzTechnicalSpecificationCE obj);
        #endregion


        #region Traer los parametros de acuerdo al cultivo
        FrzTechnicalSpecificationCE FrzTechnicalSpecification_GetParams(FrzTechnicalSpecificationCE obj);

        #endregion
    }
}
