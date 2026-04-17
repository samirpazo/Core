using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Management.Domain.Customize;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        public MngOperationCE MngDetractionCE_Validation(int DocumentNumber, int Operacion)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "AdmDetractionsCE_Validation"
                , SqlHelper.SqlParameter("DocumentNumber", DocumentNumber)
                , SqlHelper.SqlParameter("IsOperation", Operacion)
            );
            return ObjContext.Translate<MngOperationCE>(reader).FirstOrDefault();


        }
    }
}
