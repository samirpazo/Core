using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzPackingResponsibleLinesDetailCE> FrzPackingResponsibleLines_L(FrzPackingResponsibleLinesDetailCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzPackingResponsibleLines_L"
               , SqlHelper.SqlParameter("PlpID", obj.PlpID)
               );

            return ObjContext.Translate<FrzPackingResponsibleLinesDetailCE>(reader).ToList();
        }


        public List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_L(FrzPackingResponsibleLinesCE obj) //FALTA SQL
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzPackingResponsibleLinesDetail_L");


            return ObjContext.Translate<FrzPackingResponsibleLinesCE>(reader).ToList();

        }

        public FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_I(FrzPackingResponsibleLinesCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingResponsibleLinesDetail_I"
                    , SqlHelper.SqlParameter("PrlID", obj.PrlID)
                    , SqlHelper.SqlParameter("PbpID", obj.PbpID)
                    , SqlHelper.SqlParameter("PlpID", obj.PlpID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("NtpID", obj.NtpID)
                /*, SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)*/
                );
            return obj;
        }
        public List<FrzPackingResponsibleLinesCE> FrzPackingResponsibleLinesDetail_LR(FrzPackingResponsibleLinesCE obj) //FALTA SQL
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                "FrzPackingResponsibleLinesDetail_LR"
            , SqlHelper.SqlParameter("PrlID", obj.PrlID)
            , SqlHelper.SqlParameter("PlpID", obj.PlpID));

            return ObjContext.Translate<FrzPackingResponsibleLinesCE>(reader).ToList();

        }
        public FrzPackingResponsibleLinesCE FrzPackingResponsibleLinesDetail_U(FrzPackingResponsibleLinesCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzPackingResponsibleLinesDetail_U"
                    , SqlHelper.SqlParameter("RldID", obj.RldID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );
            return obj;
        }


    }
}
