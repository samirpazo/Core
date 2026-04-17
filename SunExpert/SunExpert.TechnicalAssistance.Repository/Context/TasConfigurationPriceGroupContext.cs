using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {

        #region Listar agrupaciones de configuraciones de precios por certificacion
        public List<TasConfigurationPriceGroupCE> TasConfigurationPriceGroup_L()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TasConfigurationPriceGroup_L"
                );

            return ObjContext.Translate<TasConfigurationPriceGroupCE>(reader).ToList();
        }
        #endregion

        #region Listar detalles de agrupaciones de configuraciones de precios por certificacion
        public List<TasConfigurationPriceGroupDetailCE> TasConfigurationPriceGroupDetail_L(int CpgID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "TasConfigurationPriceGroupDetail_L",
                    SqlHelper.SqlParameter("CpgID", CpgID)
                );

            return ObjContext.Translate<TasConfigurationPriceGroupDetailCE>(reader).ToList();
        }
        #endregion

    }
}
