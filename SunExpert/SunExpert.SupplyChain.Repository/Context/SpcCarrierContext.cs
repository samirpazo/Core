using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.SupplyChain.Domain;
using SunExpert.SupplyChain.Domain.Entity;
using SunExpert.SupplyChain.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.SupplyChain.Repository
{
    public partial class SupplyChainContext
    {
        public DataTableAdapter SpcCarrier_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<SpcCarrierFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "SpcCarriers_P"
                    , SqlHelper.SqlParameter("length", dtr.length)
                    ,SqlHelper.SqlParameter("Start", dtr.start)
                    ,SqlHelper.SqlParameter("Column", dtr.orderColumn)
                    ,SqlHelper.SqlParameter("Dir", dtr.orderDir)
                    ,SqlHelper.SqlParameter("Search", filter.Search)
                    //SqlHelper.SqlParameter("PsgAccount", filter.PsgAccount),
                    //SqlHelper.SqlParameter("PsgDateDesde", filter.PsgDateDesde),
                    //SqlHelper.SqlParameter("PsgDateHasta", filter.PsgDateHasta)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<SpcCarrierCE> list = ObjContext.Translate<SpcCarrierCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;
        }

        public List<SpcCarrierCE> SpcCarrier_L(SpcCarrierFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "SpcCarriers_L"
                , SqlHelper.SqlParameter("Search", obj.Search)
                , SqlHelper.SqlParameter("Type", obj.Type)
              );

            List<SpcCarrierCE> list = ObjContext.Translate<SpcCarrierCE>(reader).ToList();

            return list;
        }
    }
}
