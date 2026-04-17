using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain.Customize;
using SunExpert.SupplyChain.Domain;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.SupplyChain.Repository
{
    public partial class SupplyChainContext
    {
        public DataTableAdapter SpcTrafficViolation_P(DataTableRequest dtr)
        {
            var flt = dtr.GetFilter<SpcTrafficViolationFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SpcTrafficViolations_P"
                    , SqlHelper.SqlParameter("length", dtr.length)
                    , SqlHelper.SqlParameter("Start", dtr.start)
                    , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                    , SqlHelper.SqlParameter("Search", flt.Search)
                    , SqlHelper.SqlParameter("ViolationDate", flt.ViolationDate)
                    , SqlHelper.SqlParameter("ViolationHasta", flt.ViolationHasta)
                    , SqlHelper.SqlParameter("VehID", flt.VehID)
                    , SqlHelper.SqlParameter("SpcID", flt.SpcID)
                    , SqlHelper.SqlParameter("State", flt.State)
                    , SqlHelper.SqlParameter("ViolationLevel", flt.ViolationLevel)
                    , SqlHelper.SqlParameter("ViolationType", flt.ViolationType)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SpcTrafficViolationCE> list = ObjContext.Translate<SpcTrafficViolationCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<SpcCarrierCE> SpcTrafficViolationCarrier_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "SpcTrafficViolationsCarriers_L");

            List<SpcCarrierCE> list = ObjContext.Translate<SpcCarrierCE>(reader).ToList();

            return list;
        }

        public List<MngDriverVehicleCarrierCE> SpcTrafficViolationVehicle_L(SpcTrafficViolationFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "TasAssistementDriverCarrierVehicle_L"
                , SqlHelper.SqlParameter("SpcID", flt.SpcID)
            );

            List<MngDriverVehicleCarrierCE> list = ObjContext.Translate<MngDriverVehicleCarrierCE>(reader).ToList();

            return list;
        }
    }
}
