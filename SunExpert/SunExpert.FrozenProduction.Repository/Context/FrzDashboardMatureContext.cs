using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {

        #region Obtener el peso por tipo de seleccion flota - fondo
        public List<FrzLotProductionSelectionPalletSendPrintQrCE> FrzDashboardMaturation_WeightByTypeSelection(FrzLotProductionSelectionPalletSendFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzDashboardMaturation_WeightByTypeSelection"
                , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
                , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)
            );

            List<FrzLotProductionSelectionPalletSendPrintQrCE> list = ObjContext.Translate<FrzLotProductionSelectionPalletSendPrintQrCE>(reader).ToList();

            return list;
        }
        #endregion

    }
}
