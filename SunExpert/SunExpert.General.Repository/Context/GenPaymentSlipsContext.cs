using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        public List<GenPaymentSlipsCE> GenPaymentSlips_List(string PrsDocumentNumber, int PspReceived)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenPaymentSlips_List"
                , SqlHelper.SqlParameter("PrsDocumentNumber", PrsDocumentNumber)
                , SqlHelper.SqlParameter("PspReceived", PspReceived)
            );
            List<GenPaymentSlipsCE> list = ObjContext.Translate<GenPaymentSlipsCE>(reader).ToList();
            return list;

        }
        
        public GenPaymentSlipsCE GenPaymentSlips_U(GenPaymentSlipsUpdate obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnPaymentSlips_U"
                , SqlHelper.SqlParameter("PspID", obj.PspID)
                , SqlHelper.SqlParameter("PspReceived", obj.PspReceived)
                , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)

                , SqlHelper.SqlParameter("DeviceType", obj.DeviceType)
                , SqlHelper.SqlParameter("Brand", obj.Brand)
                , SqlHelper.SqlParameter("DeviceName", obj.DeviceName)
                , SqlHelper.SqlParameter("ModelName", obj.ModelName)
                , SqlHelper.SqlParameter("OsName", obj.OsName)
                , SqlHelper.SqlParameter("OsVersion", obj.OsVersion)
            );
            GenPaymentSlipsCE list = ObjContext.Translate<GenPaymentSlipsCE>(reader).FirstOrDefault();
            return list;

        }
    }
}
