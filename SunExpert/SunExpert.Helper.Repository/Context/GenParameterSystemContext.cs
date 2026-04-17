using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Domain;

namespace SunExpert.Helper.Repository
{
    public partial class HelperContext
    {
        public List<GenParameterSystemVarcharCE> GenParametersSystemVarchar()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenParameterSystemCE_Varchar"
           );
            List<GenParameterSystemVarcharCE> list = ObjContext.Translate<GenParameterSystemVarcharCE>(reader).ToList();
            return list;
        }
        public List<GenParameterSystemIntCE> GenParametersSystemInt()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenParameterSystemCE_int"
           );
            List<GenParameterSystemIntCE> list = ObjContext.Translate<GenParameterSystemIntCE>(reader).ToList();
            return list;
        }
        public List<GenParameterSystemTinyintCE> GenParametersSystemTinyint()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "GenParameterSystemCE_Tinyint"
           );
            List<GenParameterSystemTinyintCE> list = ObjContext.Translate<GenParameterSystemTinyintCE>(reader).ToList();
            return list;
        }
        public List<GenParameterSystemDecimalCE> GenParametersSystemDecimal()
        {
            var reader = SqlHelper.ExecuteDataReader(this
             , "GenParameterSystemCE_Decimal"
         );
            List<GenParameterSystemDecimalCE> list = ObjContext.Translate<GenParameterSystemDecimalCE>(reader).ToList();
            return list;
        }
        public List<GenParameterSystemDateTimeCE> GenParametersSystemDateTime()
        {
            var reader = SqlHelper.ExecuteDataReader(this
             , "GenParameterSystemCE_DateTime"
         );
            List<GenParameterSystemDateTimeCE> list = ObjContext.Translate<GenParameterSystemDateTimeCE>(reader).ToList();
            return list;
        }
    }
}
