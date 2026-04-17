
using System;
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public List<TasListSuppliesCE> TasAlertHistory_SuppliesNotRecommended(int FltID, DateTime date)
        {

            var reader = SqlHelper.ExecuteDataReader(
               this,
               "PrfAlertHistory_SuppliesNotRecommended",
               SqlHelper.SqlParameter("FltID", FltID),
               SqlHelper.SqlParameter("Date", date)
               );

            List<TasListSuppliesCE> exist = ObjContext.Translate<TasListSuppliesCE>(reader).ToList();

            return exist;
        }


    }
}
