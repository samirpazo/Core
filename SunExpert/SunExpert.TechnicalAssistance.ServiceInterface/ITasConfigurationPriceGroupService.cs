using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.ServiceInterface
{
    public partial interface ITechnicalAssistanceService
    {

        #region Insertar - Configuración de precios por grupo de certificaciones
        TasConfigurationPriceGroup TasConfigurationPriceGroup_Save(TasConfigurationPriceGroup obj);
        List<TasConfigurationPrise> TasConfigurationPriceRange_Save(List<TasConfigurationPrise> obj);
        #endregion


        #region Listar agrupaciones de configuraciones de precios por certificacion
        List<TasConfigurationPriceGroupCE> TasConfigurationPriceGroup_L();
        #endregion


        #region Listar detalles de agrupaciones de configuraciones de precios por certificacion
        List<TasConfigurationPriceGroupDetailCE> TasConfigurationPriceGroupDetail_L(int CpgID);
        #endregion


    }
}
