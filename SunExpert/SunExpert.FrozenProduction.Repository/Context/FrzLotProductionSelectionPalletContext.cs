using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        #region lote de produccion calibrado para armar la seleccion
        public List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPalletDed_S(FrzLotProductionSelectionPalletFilterCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLotProductionSelectionPalletDed_S"
                , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            );

            return ObjContext.Translate<FrzLotProductionSelectionPalletCE>(reader).ToList();
        }
        #endregion


        #region obtener todos las parihuelas que pertenecen a un pallet que se esta armando 
        public List<FrzLotProductionSelectionPalletCE> FrzLotProductionSelectionPallet_S(FrzLotProductionSelectionPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzLotProductionSelectionPallet_S"
                , SqlHelper.SqlParameter("TypeFrozenCategory", obj.TypeFrozenCategory)
                , SqlHelper.SqlParameter("PrsID", obj.PrsID)

            );

            return ObjContext.Translate<FrzLotProductionSelectionPalletCE>(reader).ToList();
        }
        #endregion
    }
}
