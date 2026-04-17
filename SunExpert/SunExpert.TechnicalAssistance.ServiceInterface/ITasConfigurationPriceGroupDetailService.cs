using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region Insertar - Configuración de precios por grupo de certificaciones detalle
        TasConfigurationPriceGroupDetail TasConfigurationPriceGroupDetail_Save(TasConfigurationPriceGroupDetail obj);
        #endregion

    }
}
