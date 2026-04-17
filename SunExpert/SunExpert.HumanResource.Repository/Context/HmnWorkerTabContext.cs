using SunExpert.Framework.Sql;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        public List<HmnWorkerTabCE> HmnWokerTab_List(int PrsID)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnWorkerTab_List",
            SqlHelper.SqlParameter("PrsID", PrsID)
                );
            List<HmnWorkerTabCE> list = ObjContext.Translate<HmnWorkerTabCE>(reader).ToList();

            return list;
        }
    }
}
