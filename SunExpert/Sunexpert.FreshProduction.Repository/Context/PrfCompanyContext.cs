using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region Company - Datos de la empresa
        public PrfCompanyCE PrfCompany_GetCompany()
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfCompany_GetCompany"
                );

            PrfCompanyCE dta = ObjContext.Translate<PrfCompanyCE>(reader).FirstOrDefault();

            return dta;
        }
        #endregion


    }
}
