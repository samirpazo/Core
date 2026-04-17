using System.Collections.Generic;
using SunExpert.Framework.DataRepositoryInterface;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.RepositoryInterface
{



    public partial interface ITechnicalAssistanceRepository : IRepositoryDev
    {

        #region Listar agrupaciones de configuraciones de precios por certificacion
        List<TasConfigurationPriceGroupCE> TasConfigurationPriceGroup_L();
        #endregion

        #region Listar detalles de agrupaciones de configuraciones de precios por certificacion
        List<TasConfigurationPriceGroupDetailCE> TasConfigurationPriceGroupDetail_L(int CpgID);
        #endregion

    }
}
