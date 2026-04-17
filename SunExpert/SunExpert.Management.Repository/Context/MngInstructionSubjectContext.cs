using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        #region MngInstructionSubject
        public DataTableAdapter MngInstructionSubjectByPagination(DataTableRequest dt)
        {
            MngInstructionSubjectCE obj = dt.GetFilter<MngInstructionSubjectCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "MngInstructionSubjectCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AreID", obj.AreID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngInstructionSubjectCE> list = ObjContext.Translate<MngInstructionSubjectCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        public List<MngInstructionSubjectCE> MngInstructionSubjectByList(MngInstructionSubjectCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngInstructionSubjectCE_List"
                , SqlHelper.SqlParameter("IsbSubject", obj.IsbSubject)
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("TypeInstruction", obj.TypeInstruction)
            );
            List<MngInstructionSubjectCE> list = ObjContext.Translate<MngInstructionSubjectCE>(reader).ToList();

            return list;
        }
        #endregion
    }
}
