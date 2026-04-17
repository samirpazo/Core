using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceRepository
    {

        #region Listar agrupaciones de configuraciones de precios por certificacion
        public List<TasConfigurationPriceGroupCE> TasConfigurationPriceGroup_L()
        {
            return _DbContext.TasConfigurationPriceGroup_L();
        }
        #endregion


        #region Listar detalles de agrupaciones de configuraciones de precios por certificacion
        public List<TasConfigurationPriceGroupDetailCE> TasConfigurationPriceGroupDetail_L(int CpgID)
        {
            return _DbContext.TasConfigurationPriceGroupDetail_L(CpgID);
        }
        #endregion

    }
}
