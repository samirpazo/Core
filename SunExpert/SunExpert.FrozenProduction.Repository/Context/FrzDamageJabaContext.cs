using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        #region Listar todos las jabas dañadas
        public List<FrzDamageJabaCE> FrzDamageJaba_L(FrzDamageJabaCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "FrzDamageJaba_L",
                    SqlHelper.SqlParameter("RcfID", obj.RcfID),
                    SqlHelper.SqlParameter("LlpID", obj.LlpID)
                );

            List<FrzDamageJabaCE> list = ObjContext.Translate<FrzDamageJabaCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Listar todos los lotes recepcionados filtrado por fechas
        public List<FrzReceptionFrozenSapCE> FrzDamageJaba_ListReceptionFrozen(FrzReceptionFrozenFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this,
                   "FrzDamageJaba_ListReceptionFrozen",
                   SqlHelper.SqlParameter("DateBegin", obj.DateBegin),
                   SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
               );

            List<FrzReceptionFrozenSapCE> list = ObjContext.Translate<FrzReceptionFrozenSapCE>(reader).ToList();

            return list;
        }
        #endregion

    }
}
