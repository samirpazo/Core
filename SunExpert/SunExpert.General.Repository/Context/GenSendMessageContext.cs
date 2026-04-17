using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {

        #region Send Message
        public GenSendMessageCE GenSendMessage_S()
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenSendMessage_S"
            );

            GenSendMessageCE list = ObjContext.Translate<GenSendMessageCE>(reader).FirstOrDefault();

            return list;
        }
        #endregion

        #region WhatsApp - Paginated

        public DataTableAdapter GenWhatsApp_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenWhatsApp_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenSendMessageCE> list = ObjContext.Translate<GenSendMessageCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        #endregion
    }
}
