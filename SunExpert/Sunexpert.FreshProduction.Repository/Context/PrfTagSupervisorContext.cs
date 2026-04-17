using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public PrfTagSupervisorCE PrfTagSupervisorCE_Supervisor()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfCountingBoxesPresentation_Supervisor"
                );


            PrfTagSupervisorCE tas = ObjContext.Translate<PrfTagSupervisorCE>(reader).FirstOrDefault();

            return tas;

        }

    }
}
