using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzPackingWorkStationProcessCE> FrzPackingWorkStationProcess_L(FrzPackingWorkStationProcess fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
            , "FrzPackingWorkStationProcess_L"
                , SqlHelper.SqlParameter("TrnID", fas.TrnID));

            List<FrzPackingWorkStationProcessCE> list = ObjContext.Translate<FrzPackingWorkStationProcessCE>(reader).ToList();

            foreach (var item in list)
            {
                FrzPackingAssingBingToTableCE dt = getBingAssingToTable(item);
                if (dt != null)
                {
                    item.AbbID = dt.AbbID;
                    item.TraceabilityID = dt.TraceabilityID;
                    item.TypePacking = dt.TypePacking;
                    item.PliId = dt.PliID;
                    item.TypeCultive = dt.TypeCultive ?? default(int);
                    item.TypeCrop = dt.TypeCrop ?? default(int);
                    item.VrtID = dt.VrtID ?? default(int);
                    var result = getPeriodoActivo(dt.PliID ?? default(int));

                    if (result != null)
                    {
                        item.Period = result;
                    }
                }
            }

            return list;
        }

        public FrzPackingAssingBingToTableCE getBingAssingToTable(FrzPackingWorkStationProcessCE pwp)
        {
            FrzPackingAssingBingToTableCE obj = new FrzPackingAssingBingToTableCE();

            var reader = SqlHelper.ExecuteDataReader(this,
                "getBingAssingToTable_L"
                , SqlHelper.SqlParameter("PwpID", pwp.PwpID));

            obj = ObjContext.Translate<FrzPackingAssingBingToTableCE>(reader).FirstOrDefault();

            return obj;
        }
    }
}
