using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    //public class FrzDollProccessContext
    public partial class FrozenProductionContext
    {

        public List<FrzLotProductionSelectionPalletCE> FrzDollProccess_palletGoing(FrzDollProccessFilterPalletCE filter)
        {

            var reader = SqlHelper.ExecuteDataReader(this
                , "FrzDollProccess_palletGoing"
                , SqlHelper.SqlParameter("SplID", filter.SplID)

            );

            return ObjContext.Translate<FrzLotProductionSelectionPalletCE>(reader).ToList();

        }

        public List<FrzDollProccessCE> FrzDollProccess_L(FrzDollProccessFilterPalletCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "FrzDollProccess_L"
          /* , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
           , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)*/

          );

            return ObjContext.Translate<FrzDollProccessCE>(reader).ToList();
        }

        public List<FrzDollProccessCE> FrzDollProccess_Storage_L(FrzDollProccessCE fil)
        {
            var reader = SqlHelper.ExecuteDataReader(this
              , "FrzDollProccess_Storage_L"
              , SqlHelper.SqlParameter("TypeCultive", fil.TypeCultive)
          );

            return ObjContext.Translate<FrzDollProccessCE>(reader).ToList();
        }


        public List<FrzDollProccessCE> FrzCtnDollTable_Filter(FrzDollProccessCE fil)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzCtnDollTable_Filter"
                    , SqlHelper.SqlParameter("TypeSelectionFrozen", fil.TypeSelectionFrozen)
                    , SqlHelper.SqlParameter("TypeFrozenCategory", fil.TypeFrozenCategory)
                    , SqlHelper.SqlParameter("TypeCultive", fil.TypeCultive)
                );

            List<FrzDollProccessCE> list = ObjContext.Translate<FrzDollProccessCE>(reader).ToList();

            return list;
        }

        public FrzDollProccessCE savePosition(FrzDollProccessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this
                   , "FrzCtnDollTable_savePosition"
                   , SqlHelper.SqlParameter("DlpQuantity", obj.DlpQuantity)
                   , SqlHelper.SqlParameter("DlpID", obj.DlpID)
                   , SqlHelper.SqlParameter("DlpRow", obj.DlpRow)
                   , SqlHelper.SqlParameter("DlpCol", obj.DlpCol)
                   , SqlHelper.SqlParameter("DlpCodBase", obj.DlpCodBase)
                   , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                   , SqlHelper.SqlParameter("LncID", obj.LncID)
                   , SqlHelper.SqlParameter("DlpStatusObservation", obj.DlpStatusObservation)
                   , SqlHelper.SqlParameter("DlpTypeDiscard", obj.DlpTypeDiscard)
                   , SqlHelper.SqlParameter("DeleteRow", obj.DeleteRow)
               );



            return ObjContext.Translate<FrzDollProccessCE>(reader).FirstOrDefault();
        }

        public FrzDollProccessCE getDlpCodBase(FrzDollProccessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this
                   , "FrzCtnDollTable_getDlpCodBase"
                   , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               );



            return ObjContext.Translate<FrzDollProccessCE>(reader).FirstOrDefault();
        }
        public FrzDollProccessCE FrzDollProccess_saveDiscard(FrzDollProccessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                   this
                   , "FrzDollProccessDiscard_I"
                   , SqlHelper.SqlParameter("DlpQuantity", obj.DlpQuantity)
                   , SqlHelper.SqlParameter("DlpID", obj.DlpID)
                   , SqlHelper.SqlParameter("DlpRow", obj.DlpRow)
                   , SqlHelper.SqlParameter("DlpCol", obj.DlpCol)
                   , SqlHelper.SqlParameter("DlpCodBase", obj.DlpCodBase)
                   , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                   , SqlHelper.SqlParameter("LncID", obj.LncID)
                   , SqlHelper.SqlParameter("DlpStatusObservation", obj.DlpStatusObservation)
                   , SqlHelper.SqlParameter("DlpTypeDiscard", obj.DlpTypeDiscard)
                   , SqlHelper.SqlParameter("DeleteRow", obj.DeleteRow)
               );

            return ObjContext.Translate<FrzDollProccessCE>(reader).FirstOrDefault();
        }
    }
}
