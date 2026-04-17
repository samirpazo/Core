using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionRepository
    {
        #region Actualizar los parametros de especificaciones tecnicas
        public FrzTechnicalSpecificationCE FrzTechnicalSpecification_save(FrzTechnicalSpecificationCE obj)
        {
            return _DbContext.FrzTechnicalSpecification_save(obj);
        }
        #endregion


        #region Traer los parametros de acuerdo al cultivo
        public FrzTechnicalSpecificationCE FrzTechnicalSpecification_GetParams(FrzTechnicalSpecificationCE obj)
        {
            return _DbContext.FrzTechnicalSpecification_GetParams(obj);
        }
        #endregion
    }
}
