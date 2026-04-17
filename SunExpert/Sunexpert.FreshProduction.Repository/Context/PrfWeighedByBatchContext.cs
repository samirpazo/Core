using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using SunExpert.Framework.Sql;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {

        #region Weighed By Batch - Cargar Puertas All
        public List<PrfWeighedByBatchDoorCE> PrWeighedByBatchDoorAll_L(PrfWeighedByBatchFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfWeighedByBatchDoorAll_L",
                    SqlHelper.SqlParameter("TypeShip", obj.TypeShip)
                );

            List<PrfWeighedByBatchDoorCE> list = ObjContext.Translate<PrfWeighedByBatchDoorCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Weighed By Batch - Cargar Guia de Cosecha
        public List<PrfWeighedByBatchGuideCE> PrWeighedByBatchGuide_L(PrfWeighedByBatchFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfWeighedByBatchGuide_L"
                    , SqlHelper.SqlParameter("xPrint", obj.xPrint)
                    , SqlHelper.SqlParameter("xDate", obj.xDate)
                    , SqlHelper.SqlParameter("TypeShip", obj.TypeShip)
                );

            List<PrfWeighedByBatchGuideCE> list = ObjContext.Translate<PrfWeighedByBatchGuideCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Weighed By Batch - Cargar Puerta
        public List<PrfWeighedByBatchDoorCE> PrWeighedByBatchDoor_L(PrfWeighedByBatchFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfWeighedByBatchDoor_L"
                    , SqlHelper.SqlParameter("TypeDoor", obj.TypeDoor)
                    , SqlHelper.SqlParameter("TypeShip", obj.TypeShip)
                );

            List<PrfWeighedByBatchDoorCE> list = ObjContext.Translate<PrfWeighedByBatchDoorCE>(reader).ToList();

            return list;
        }
        #endregion

        #region Weighed By Batch - Cargar Pesados
        public List<PrfWeighedByBatchCE> PrWeighedByBatch_L(PrfWeighedByBatchFilter obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this,
                    "PrfWeighedByBatch_L"
                    , SqlHelper.SqlParameter("RcfID", obj.RcfID)
                    , SqlHelper.SqlParameter("RcfGngID", obj.RcfGngID)
                    , SqlHelper.SqlParameter("TypeDoor", obj.TypeDoor)
                    , SqlHelper.SqlParameter("xPrint", obj.xPrint)
                );

            List<PrfWeighedByBatchCE> list = ObjContext.Translate<PrfWeighedByBatchCE>(reader).ToList();

            return list;
        }
        #endregion

        public List<PrfWeighedByBatchCE> PrfWeighedByBatch_S(string HvsID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "PrfWeighedByBatch_S",
                SqlHelper.SqlParameter("RcfNumberHarvestGuide", HvsID)
                );

            List<PrfWeighedByBatchCE> list = ObjContext.Translate<PrfWeighedByBatchCE>(reader).ToList();

            return list;
        }


    }
}
