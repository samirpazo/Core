using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        #region Actualizar los parametros de especificaciones tecnicas
        public FrzTechnicalSpecificationCE FrzTechnicalSpecification_save(FrzTechnicalSpecificationCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzTechnicalSpecification_U"
                    , SqlHelper.SqlParameter("BrixMin", obj.BrixMin)
                    , SqlHelper.SqlParameter("BrixMax", obj.BrixMax)
                    , SqlHelper.SqlParameter("AcidityMin", obj.AcidityMin)
                    , SqlHelper.SqlParameter("AcidityMax", obj.AcidityMax)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );

            return obj;
        }
        #endregion


        #region Traer los parametros de acuerdo al cultivo
        public FrzTechnicalSpecificationCE FrzTechnicalSpecification_GetParams(FrzTechnicalSpecificationCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzTechnicalSpecification_GetParams"
                    , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
                );

            FrzTechnicalSpecificationCE dat = ObjContext.Translate<FrzTechnicalSpecificationCE>(reader).FirstOrDefault();

            return dat;
        }
        #endregion

    }
}
