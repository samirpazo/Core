using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Sale.Domain;
using SunExpert.Sale.Domain.Customize;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.Sale.Repository
{
    public partial class SaleContext
    {
        public DataTableAdapter SleCriteriaCollection_P(DataTableRequest dtr)
        {
            var reader = SqlHelper.ExecuteDataReader(this, "SleCriteriaCollection_P",
            SqlHelper.SqlParameter("Length", dtr.length),
            SqlHelper.SqlParameter("Start", dtr.start),
            SqlHelper.SqlParameter("Column", dtr.orderColumn),
            SqlHelper.SqlParameter("Dir", dtr.orderDir),
            SqlHelper.SqlParameter("Search", dtr.searchText)

            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SleCriteriaCollectionCE> list = ObjContext.Translate<SleCriteriaCollectionCE>(reader).ToList();
            DataTableAdapter da = new DataTableAdapter(dtr.draw, list, rt);
            return da;
        }
        public List<SleCriteriaAdvanceCE> SleCriteriaAdvance_List()
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "SleCriteriaAdvance_List");
            List<SleCriteriaAdvanceCE> list = ObjContext.Translate<SleCriteriaAdvanceCE>(reader).ToList();
            return list;
        }
        public List<PrfPackingCustomerCE> PrfPackingCustomer_List(string search)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfPackingCustomer_List"
                 , SqlHelper.SqlParameter("Search", search));
            List<PrfPackingCustomerCE> list = ObjContext.Translate<PrfPackingCustomerCE>(reader).ToList();
            return list;
        }

    }
}
