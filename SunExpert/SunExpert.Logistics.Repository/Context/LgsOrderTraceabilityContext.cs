using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Logistics.Domain.Entity;

namespace SunExpert.Logistics.Repository.Context
{
    public partial class LogisticsContext
    {
        public List<LgsOrderTraceability> LgsOrderTraceability_List(string ArtCode)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "LgsOrderTraceability_List"
                , SqlHelper.SqlParameter("ArtCode", ArtCode)
            );
            return ObjContext.Translate<LgsOrderTraceability>(reader).ToList();
        }
    }
}
