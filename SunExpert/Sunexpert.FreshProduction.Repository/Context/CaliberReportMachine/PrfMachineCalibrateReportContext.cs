using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public List<PrfMachineCalibrationReportCE> PrfMachineCalibrateReport_List(PrfMachineCalibrationReportCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfConvMachineCalibrationReport_L",
                  SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                  SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                //SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
                );

            return ObjContext.Translate<PrfMachineCalibrationReportCE>(reader).ToList();
        }
    }
}
