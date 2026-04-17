using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public List<FrzChamberPrePackingCE> FrzChamberPrePacking_Dispatch(FrzChamberPrePackingCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
                , "FrzChamberPrePacking_Dispatch"
                , SqlHelper.SqlParameter("DateBegin", obj.DateBegin)
                , SqlHelper.SqlParameter("DateEnd", obj.DateEnd)
                , SqlHelper.SqlParameter("CppCorrelative", obj.CppCorrelative)
                , SqlHelper.SqlParameter("CumID", obj.CumID)
                , SqlHelper.SqlParameter("TypeCut", obj.TypeCut)
                , SqlHelper.SqlParameter("TypePacking", obj.TypePacking)
               );
            List<FrzChamberPrePackingCE> ListPrePacking = ObjContext.Translate<FrzChamberPrePackingCE>(reader).ToList();
            foreach (var item in ListPrePacking)
            {
                item.ListPackingDetails = getPrePackingDetail1(item);
            }
            return ListPrePacking;
        }
        private List<FrzChamberPrePackingDetailCE> getPrePackingDetail1(FrzChamberPrePackingCE item)
        {
            var reader = SqlHelper.ExecuteDataReader(
              this
              , "FrzChamberPrePackingDetail_List"
              , SqlHelper.SqlParameter("CppID", item.CppID)
              , SqlHelper.SqlParameter("isPrePiscking", 1)
              );

            return ObjContext.Translate<FrzChamberPrePackingDetailCE>(reader).ToList();
        }
        public int FrzChamberDispatchByPicking_I(int CpdID, FrzChamberDispatchPickingCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzChamberDispatchByPickingDetail_I"
                    , SqlHelper.SqlParameter("CpdID", CpdID)
                    , SqlHelper.SqlParameter("TypeDispatch", obj.TypeDispatch)
                    , SqlHelper.SqlParameter("CdtWarehouses", obj.CdtWarehouses)
                    , SqlHelper.SqlParameter("CdtID", obj.CdtID)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );
            return 0;
        }
        //public int FrzChamberDispatchByPicking_I_CB ( FrzChamberDispatchPickingCE obj)
        //{
        //    SqlHelper.ExecuteSqlCommand(
        //            this,
        //            "FrzChamberDispatchByPicking_I"
        //            , SqlHelper.SqlParameter("CppID", obj.CppID)
        //            , SqlHelper.SqlParameter("PppID", obj.PppID)
        //            , SqlHelper.SqlParameter("NumberBox", obj.NumberBox)
        //            , SqlHelper.SqlParameter("WeightNet", obj.WeightNet)
        //            , SqlHelper.SqlParameter("WeightGross", obj.WeightGross)
        //            , SqlHelper.SqlParameter("CodeCorrelative", obj.CodeCorrelative)
        //            , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
        //            , SqlHelper.SqlParameter("UsrUpdateID",obj.UsrUpdateID)
        //        );
        //    return 0;
        //}


    }
}
