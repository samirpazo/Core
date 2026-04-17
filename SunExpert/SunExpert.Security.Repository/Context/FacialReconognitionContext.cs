
using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;

namespace SunExpert.Security.Repository
{
    public partial class SecurityContext
    {
        public List<FacialReconognitionCE> FacialReconognition_L(int areID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FacialReconognition_L"
                    , SqlHelper.SqlParameter("areID", areID)
                );

            List<FacialReconognitionCE> list = ObjContext.Translate<FacialReconognitionCE>(reader).ToList();

            return list;
        }
    }
}
