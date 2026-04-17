using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Repository
{
    //internal class ReceptionPlantContext
    public partial class TechnicalAssistanceContext
    {
        public List<TasReceptionFreshCE> PrfReceptionPlant_L(TasReceptionFreshCE dtr)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfReceptionPlant_L"
                , SqlHelper.SqlParameter("Search", dtr.Search)
                , SqlHelper.SqlParameter("DateBegin", dtr.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", dtr.DateEnd)

                );

            var list = ObjContext.Translate<TasReceptionFreshCE>(reader).ToList();


            return list;
        }

        public List<LgsReferralGuideCE> TasReceptionPlantList_Data(string RegSerie, string RegNumber)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsReferralGuide_L"
                , SqlHelper.SqlParameter("RegSerie", RegSerie)
                , SqlHelper.SqlParameter("RegNumber", RegNumber)

                );

            var list = ObjContext.Translate<LgsReferralGuideCE>(reader).ToList();


            return list;
        }

    }
}
