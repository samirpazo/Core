using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.SupplyChain.Repository
{
    public partial class SupplyChainContext
    {
        public DataTableAdapter SpcDocument_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<SpcDocumentFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SpcDocuments_P"
                    , SqlHelper.SqlParameter("length", dtr.length)
                    , SqlHelper.SqlParameter("Start", dtr.start)
                    , SqlHelper.SqlParameter("Column", dtr.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dtr.orderDir)
                    , SqlHelper.SqlParameter("Search", dtr.searchText)
                    , SqlHelper.SqlParameter("SpcID", filter.SpcID)

                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SpcDocumentCE> list = ObjContext.Translate<SpcDocumentCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<SpcDocument> SpcDocument_L(int SpcID)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "SpcDocuments_L"
                , SqlHelper.SqlParameter("SpcID", SpcID)
              );

            List<SpcDocument> list = ObjContext.Translate<SpcDocument>(reader).ToList();

            return list;
        }
    }
}
