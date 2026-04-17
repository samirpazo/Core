using SunExpert.Crm.Domain.Customize;
using SunExpert.Crm.Domain.Filter;
using SunExpert.Framework.Sql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Crm.Repository
{
    public partial class CrmContext
    {
        public List<CrmHomeGetStatsCE> CrmHome_getStats(CrmHomeFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "CrmHome_getStats",
                SqlHelper.SqlParameter("DocDateBegin", obj.DocDateBegin),
                SqlHelper.SqlParameter("DocDateEnd", obj.DocDateEnd),
                SqlHelper.SqlParameter("CardCode", obj.CardCode)
            );
            var list = ObjContext.Translate<CrmHomeGetStatsCE>(reader).ToList();
            return list;
        }
    }
}
