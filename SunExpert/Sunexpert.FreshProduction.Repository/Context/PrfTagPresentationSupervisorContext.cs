using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        public List<PrfTagPresentationSupervisorCE> PrfTagPresentationSupervisor_Print(byte TypeArea)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfTagPresentationSupervisor_Print"
                    , SqlHelper.SqlParameter("TypeArea", TypeArea)
                );

            List<PrfTagPresentationSupervisorCE> dta = ObjContext.Translate<PrfTagPresentationSupervisorCE>(reader).ToList();
            reader.NextResult();

            if (dta != null)
            {
                foreach (var item in dta)
                {
                    item.itemsDetail = ObjContext.Translate<PrfTagPresentationSupervisorCountCE>(reader).ToList();

                }
            }

            return dta;
        }

        public List<PrfTagLotproductionCE> PrfTagLotproduction_List(PrfTagLotproductionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "PrfTagLotproduction_List",
                    SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop),
                    SqlHelper.SqlParameter("TypeDestiny", obj.TypeDestiny)


                );

            List<PrfTagLotproductionCE> list = ObjContext.Translate<PrfTagLotproductionCE>(reader).ToList();
            return list;
        }


    }
}
