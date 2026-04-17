using System.Collections.Generic;
using System.Linq;
using Sunexpert.FreshProduction.Domain;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Customize.PrfTurn;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;

namespace Sunexpert.FreshProduction.Repository
{
    public partial class FreshProductionContext
    {
        public DataTableAdapter PrfTurn_P(DataTableRequest dt)
        {
            PrfTurnCE usr = dt.GetFilter<PrfTurnCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "PrfTurn_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("TypeAre", usr.TypeAre)
                , SqlHelper.SqlParameter("TypeShip", usr.TypeShip)

                );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<PrfTurnCE> list = ObjContext.Translate<PrfTurnCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<PrfTurnCE> turnexist_List(int typearea)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfTurnRepeat_List"
                , SqlHelper.SqlParameter("typearea", typearea));
            List<PrfTurnCE> list = ObjContext.Translate<PrfTurnCE>(reader).ToList();
            if (list.Count > 0)
            {
                reader.NextResult();
                list[0].PrfTurnStopCE = ObjContext.Translate<PrfTurnStopCE>(reader).FirstOrDefault();
                reader.NextResult();
                list[0].PrfTurnPresentationCE = ObjContext.Translate<PrfTurnPresentationCE>(reader).FirstOrDefault();

            }

            return list;
        }
        public PrfTurnCE TurnProdutivity_ReceptionFresh(PrfTurnCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfProductivity_ReceptionFresh"
                , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                , SqlHelper.SqlParameter("xFlag", obj.xFlag)
            );


            PrfTurnCE list = ObjContext.Translate<PrfTurnCE>(reader).FirstOrDefault();
            reader.NextResult();

            if (obj.xFlag == 1)
            {

                list.PrfTurnPackingEurHeaderCE = ObjContext.Translate<PrfTurnPackingEurHeaderCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnPackingEurWorkerCE = ObjContext.Translate<PrfTurnPackingEurWorkerCE>(reader).ToList();
                reader.NextResult();


                list.QuantityWorker = ObjContext.Translate<int>(reader).FirstOrDefault();

                reader.NextResult();
                list.PUtilization = ObjContext.Translate<decimal?>(reader).FirstOrDefault();
                reader.NextResult();
                list.PEfficiency = ObjContext.Translate<decimal?>(reader).FirstOrDefault();
                reader.NextResult();
                list.pProductivity = ObjContext.Translate<decimal?>(reader).FirstOrDefault();
                reader.NextResult();
                list.HoursWorked = ObjContext.Translate<decimal?>(reader).FirstOrDefault();
                reader.NextResult();
                list.Hours = ObjContext.Translate<decimal?>(reader).FirstOrDefault();

                reader.NextResult();
                list.QuantityxHR = ObjContext.Translate<decimal?>(reader).FirstOrDefault();
                reader.NextResult();
                list.ExpectationxHR = ObjContext.Translate<decimal?>(reader).FirstOrDefault();
                reader.NextResult();
                list.BoxesxHR = ObjContext.Translate<decimal?>(reader).FirstOrDefault();
                reader.NextResult();
                list.BRIX = ObjContext.Translate<decimal?>(reader).FirstOrDefault();
                reader.NextResult();
                list.NumberNoReceptions = ObjContext.Translate<int?>(reader).FirstOrDefault();
                reader.NextResult();
                list.NumberBoxesNoReceptions = ObjContext.Translate<int?>(reader).FirstOrDefault();
                reader.NextResult();
                list.Varieties = ObjContext.Translate<PrfReceptionFreshCE>(reader).ToList();
                reader.NextResult();
                list.Zones = ObjContext.Translate<PrfReceptionFreshCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnReceptionFreshTruckCE = ObjContext.Translate<PrfTurnReceptionFreshTruckCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnReceptionFreshUnloadStopCE = ObjContext.Translate<PrfTurnReceptionFreshUnloadStopCE>(reader).ToList();
                reader.NextResult();


                list.PrfTurnWorkerTransferCE = ObjContext.Translate<PrfTurnWorkerTransferCE>(reader).ToList();





            }

            if (obj.xFlag == 2)
            {
                list.PrfTurnPackingEurHeaderCE = ObjContext.Translate<PrfTurnPackingEurHeaderCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnPackingEurStopCE = ObjContext.Translate<PrfTurnPackingEurStopCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnPackingEurWorkerCE = ObjContext.Translate<PrfTurnPackingEurWorkerCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnPackingEurSupplyingCE = ObjContext.Translate<PrfTurnPackingEurSupplyingCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnPackingEurKGCE = ObjContext.Translate<PrfTurnPackingEurKGCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnWorkerTransferCE = ObjContext.Translate<PrfTurnWorkerTransferCE>(reader).ToList();
            }

            if (obj.xFlag == 3)
            {
                list.PrfTurnPackingEurHeaderCE = ObjContext.Translate<PrfTurnPackingEurHeaderCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnPackingEurWorkerCE = ObjContext.Translate<PrfTurnPackingEurWorkerCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnCalibratedSupplyCE = ObjContext.Translate<PrfTurnCalibratedSupplyCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnCalibratedSupplyCaliberCE = ObjContext.Translate<PrfTurnCalibratedSupplyCaliberCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnWorkerTransferCE = ObjContext.Translate<PrfTurnWorkerTransferCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnCalibratedSupplyAllCE = ObjContext.Translate<PrfTurnCalibratedSupplyAllCE>(reader).ToList();
            }

            if (obj.xFlag == 4)
            {
                list.PrfTurnPackingEurHeaderCE = ObjContext.Translate<PrfTurnPackingEurHeaderCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnPackingEurWorkerCE = ObjContext.Translate<PrfTurnPackingEurWorkerCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnCalibratedSupplyCE = ObjContext.Translate<PrfTurnCalibratedSupplyCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnCalibratedSupplyCaliberCE = ObjContext.Translate<PrfTurnCalibratedSupplyCaliberCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnWorkerTransferCE = ObjContext.Translate<PrfTurnWorkerTransferCE>(reader).ToList();
                reader.NextResult();

                list.PrfTurnCalibratedSupplyAllCE = ObjContext.Translate<PrfTurnCalibratedSupplyAllCE>(reader).ToList();
            }

            return list;
        }

        #region Turn - Listar todos los Turnos activos
        public List<PrfTurnInProcessCE> PrfTurnInProcess_L(byte TypeShip, byte? TypeArea)
        {
            var reader = SqlHelper.ExecuteDataReader(this,
                 "PrfTurnInProcess_L"
                 , SqlHelper.SqlParameter("TypeArea", TypeArea)
                 , SqlHelper.SqlParameter("TypeShip", TypeShip)
                );
            List<PrfTurnInProcessCE> list = ObjContext.Translate<PrfTurnInProcessCE>(reader).ToList();

            return list;
        }
        #endregion



        public List<PrfTurnCE> FrzCtnActiveTurn(PrfTurnCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzCtnActiveTurn"
           , SqlHelper.SqlParameter("TypeArea", obj.TypeArea)

           );

            List<PrfTurnCE> list = ObjContext.Translate<PrfTurnCE>(reader).ToList();

            return list;
        }

        public List<PrfTurnCE> PrfCtnActiveTurn(PrfTurnCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
            , "PrfCtnActiveTurn"
            , SqlHelper.SqlParameter("TypeArea", obj.TypeArea)
            //, SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
            , SqlHelper.SqlParameter("TypeShip", obj.TypeShip)
           );

            List<PrfTurnCE> list = ObjContext.Translate<PrfTurnCE>(reader).ToList();

            return list;
        }



    }
}

