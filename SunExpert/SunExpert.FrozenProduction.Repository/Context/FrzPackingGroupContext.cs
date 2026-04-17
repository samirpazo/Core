using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzPackingGroup_P(DataTableRequest dt)
        {
            FrzPackingGroup usr = dt.GetFilter<FrzPackingGroup>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzPackingGroup_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzPackingGroupCE> list = ObjContext.Translate<FrzPackingGroupCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzPackingGroupDetailCE> FrzPackingGroupDetail_L(FrzPackingGroup obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzPackingGroupDetail_L",
                   SqlHelper.SqlParameter("PggID", obj.PggID)

               );

            List<FrzPackingGroupDetailCE> list = ObjContext.Translate<FrzPackingGroupDetailCE>(reader).ToList();

            return list;
        }

        public List<FrzPackingGroup> FrzPackingGroup_L(FrzPackingGroup obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzPackingGroup_L",
                   SqlHelper.SqlParameter("TypeZoneWork", obj.TypeZoneWork)
                  );

            List<FrzPackingGroup> list = ObjContext.Translate<FrzPackingGroup>(reader).ToList();

            return list;
        }

        public List<FrzPackingGroupDetailCE> FrzPackingGroup_ListLinesIn(FrzPackingAssistanceLineInProcess obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzPackingGroupDetailLinesIn_L",
                   SqlHelper.SqlParameter("PggID", obj.PggID)
                   , SqlHelper.SqlParameter("PliID", obj.PliID)

               );

            List<FrzPackingGroupDetailCE> list = ObjContext.Translate<FrzPackingGroupDetailCE>(reader).ToList();

            return list;
        }

        public List<FrzPackingGroupDetailCE> FrzPackingGroup_ListLinesOut(FrzPackingAssistanceLineOutProcess obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzPackingGroupDetailLinesOut_L",
                   SqlHelper.SqlParameter("PggID", obj.PggID)
                   , SqlHelper.SqlParameter("PlpId", obj.PlpId)

               );

            List<FrzPackingGroupDetailCE> list = ObjContext.Translate<FrzPackingGroupDetailCE>(reader).ToList();

            return list;
        }
    }
}
