using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public FrzChamberPrePackingDispatchCE FrzChamberPrePackingDispatch_Get(FrzChamberPrePackingDispatch fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberPrePackingDispatch_Get"
                , SqlHelper.SqlParameter("CppID", fas.CppID));

            FrzChamberPrePackingDispatchCE obj = ObjContext.Translate<FrzChamberPrePackingDispatchCE>(reader).FirstOrDefault();
            //reader.NextResult();
            if (obj != null)
            {
                obj.dispatchDetails = getDatails(obj);
            }
            return obj;
        }

        private List<FrzChamberPrePackingDispatchDetailCE> getDatails(FrzChamberPrePackingDispatchCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberPrePackingDispatchDetail_Get"
                , SqlHelper.SqlParameter("PppID", obj.PppID));

            return ObjContext.Translate<FrzChamberPrePackingDispatchDetailCE>(reader).ToList();
        }

        public List<FrzChamberPrePackingDispatchCE> FrzChamberPrePackingDispatch_GetGuide(FrzChamberPrePackingDispatchCE fas)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzChamberPrePackingDispatch_GetGuide"
                , SqlHelper.SqlParameter("DateBegin", fas.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", fas.DateEnd));

            List<FrzChamberPrePackingDispatchCE> list = ObjContext.Translate<FrzChamberPrePackingDispatchCE>(reader).ToList();
            //reader.NextResult();
            if (list != null)
            {
                foreach (var item in list)
                {
                    item.dispatchDetails = getDatails(item);
                }
            }
            return list;
        }
    }
}
