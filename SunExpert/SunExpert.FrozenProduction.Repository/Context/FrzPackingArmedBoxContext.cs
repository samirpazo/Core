using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzPackingArmedBoxCE> FrzPackingArmedBox_list(FrzPackingArmedBoxCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingArmedBox_L"
               , SqlHelper.SqlParameter("CecIDs", obj.CecIDs)
               );
            List<FrzPackingArmedBoxCE> list = ObjContext.Translate<FrzPackingArmedBoxCE>(reader).ToList();

            foreach (var item in list)
            {
                item.boxDetails = getBoxDetail(item);
            }
            return list;
        }

        public List<FrzPackingArmedBoxCE> FrzPackingArmedBox_ListPeriods(FrzPackingArmedBoxCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingArmedBox_L_Periods"
               , SqlHelper.SqlParameter("PipID", obj.PipID)
               );
            List<FrzPackingArmedBoxCE> list = ObjContext.Translate<FrzPackingArmedBoxCE>(reader).ToList();

            foreach (var item in list)
            {
                item.boxDetails = getBoxDetail(item);
            }
            return list;
        }

        private List<FrzPackingArmedBoxDetailCE> getBoxDetail(FrzPackingArmedBoxCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingArmedBox_L_Detail"
               , SqlHelper.SqlParameter("PaxID", item.PaxID)
               );
            List<FrzPackingArmedBoxDetailCE> list = ObjContext.Translate<FrzPackingArmedBoxDetailCE>(reader).ToList();

            return list;
        }
    }
}
