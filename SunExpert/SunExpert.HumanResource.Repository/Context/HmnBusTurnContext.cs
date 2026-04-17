using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.HumanResource.Domain.Customize;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {
        #region Validar si hay un turno activo
        public HmnBusTurnCE HmnBusTurn_Active(HmnBusTurnCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnBusTurn_Active"
                    , SqlHelper.SqlParameter("BscDniDriver", obj.BscDniDriver)
                    , SqlHelper.SqlParameter("BtrDateBegin", obj.BtrDateBegin)
                );

            obj = ObjContext.Translate<HmnBusTurnCE>(reader).FirstOrDefault();

            return obj;
        }
        #endregion


        #region Obtener cuantas personas van subiendo
        public HmnBusTurnCE HmnEntryPersonBus_QuantityByTurnActive(HmnBusTurnCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HmnEntryPersonBus_QuantityByTurnActive"
                    , SqlHelper.SqlParameter("BtrID", obj.BtrID)
                );

            obj = ObjContext.Translate<HmnBusTurnCE>(reader).FirstOrDefault();

            return obj;
        }
        #endregion
    }
}
