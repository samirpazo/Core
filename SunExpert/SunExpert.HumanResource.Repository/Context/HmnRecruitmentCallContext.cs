using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Entity;
using System.Collections.Generic;
using System.Linq;


namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region Listar
        public List<HmnRecruitmentCall> HmnRecruitmentCall_L()
        {
            var reader = SqlHelper.ExecuteDataReader(this, "HmnRecruitmentCall_L");
            List<HmnRecruitmentCall> list = ObjContext.Translate<HmnRecruitmentCall>(reader).ToList();
            return list;
        }
        #endregion
    }
}
