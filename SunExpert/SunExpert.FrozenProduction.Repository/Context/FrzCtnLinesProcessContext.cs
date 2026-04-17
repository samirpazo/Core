using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SunExpert.Framework.Sql;
using SunExpert.FrozenProduction.Domain.Customize;
using SunExpert.FrozenProduction.Domain.Filter;
using SunExpert.Helper.Plugin;

namespace SunExpert.FrozenProduction.Repository
{
    public partial class FrozenProductionContext
    {
        public DataTableAdapter FrzCtnLinesProcess_P(DataTableRequest dt)
        {
            FrzCtnLinesProcessCE usr = dt.GetFilter<FrzCtnLinesProcessCE>();

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCtnLinesProcess_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            //, SqlHelper.SqlParameter("TypeCultive", usr.TypeCultive)
            );
            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<FrzCtnLinesProcessCE> list = ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLineIdCat_L(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnLineIdCat_L"
               , SqlHelper.SqlParameter("categoriaID", obj.PdcID)
               );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }

        public List<FrzDollTableVP_ListCE> FrzDollTableVP_List(FrzDollTableVP_ListFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "FrzDollTableVP_List"
                    , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                );

            List<FrzDollTableVP_ListCE> list = ObjContext.Translate<FrzDollTableVP_ListCE>(reader).ToList();

            return list;
        }

        public List<FrzCtnLinesProcessCE> FrzCtnListLines_L(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnListLines_L"
               , SqlHelper.SqlParameter("NtpID", obj.NtpID)
               //, SqlHelper.SqlParameter("DateProcess", obj.DateProcess)
               , SqlHelper.SqlParameter("TrnID", obj.TrnID)
               //, SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }


        public List<FrzCtnLinesProcessCE> FrzCtnListTablesBy_ID(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnListTablesBy_ID"
               , SqlHelper.SqlParameter("ClpID", obj.ClpID)
               );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }


        public List<FrzCtnLinesProcessCE> FrzCtnCmptGroupPerson(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnCmptGroupPerson"
               //, SqlHelper.SqlParameter("DateProcess", obj.DateProcess)
               , SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
               , SqlHelper.SqlParameter("TrnID", obj.TrnID)
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
               );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }



        public List<FrzCtnLinesProcessCE> FrzCtnGroupsByTables_ID(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnGroupsByTables_ID"
               , SqlHelper.SqlParameter("PdgID", obj.PdgID)
               );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }



        public List<FrzCtnLinesProcessCE> FrzCtnExitCatByCategory_ID(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnExitCatByCategory_ID"
               , SqlHelper.SqlParameter("PdcID", obj.PdcID)
               );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }

        #region Obtener las lineas de producción activas
        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcess_ListActive(FrzCtnLinesProcessCE fil)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzCtnLinesProcess_ListActive"
                , SqlHelper.SqlParameter("TypeCultive", fil.TypeCultive)
            );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }
        #endregion




        public int FrzCtnLinesProcess_SaveTrfs(int PgdID, int PdgIDOrigin, int PdgIDDestiny, int UsrCreateID, int UsrUpdateID, int ClpID, DateTime LpmHourTransferPerson, int TrnID, int? CttID)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzProductionGroupDetail_UPD_G"
                    , SqlHelper.SqlParameter("PgdID", PgdID)
                    , SqlHelper.SqlParameter("PdgIDOrigin", PdgIDOrigin)
                    , SqlHelper.SqlParameter("PdgIDDestiny", PdgIDDestiny)
                    , SqlHelper.SqlParameter("UsrCreateID", UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
                    , SqlHelper.SqlParameter("ClpID", ClpID)
                    , SqlHelper.SqlParameter("LpmHourTransferPerson", LpmHourTransferPerson)
                    , SqlHelper.SqlParameter("TrnID", TrnID)
                    , SqlHelper.SqlParameter("CttID", CttID)


                );


            return 0;
        }




        public FrzProductionLineInitialCE FrzProductionLineInitial(FrzProductionLineInitialCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "FrzProductionLineInitial"
                //, SqlHelper.SqlParameter("DateProcess", obj.DateProcess)
                , SqlHelper.SqlParameter("TrnID", obj.TrnID)
                , SqlHelper.SqlParameter("LncID", obj.LncID)
                , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
           );

            return ObjContext.Translate<FrzProductionLineInitialCE>(reader).FirstOrDefault();
        }



        public int FrzCtnAssistanceGroupPerson_I(int PgdID, int ClpID, int PdgID, DateTime LpmHourInitial, int UsrCreateID, int UsrUpdateID)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnAssistanceGroupPerson_I"
                    , SqlHelper.SqlParameter("PgdID", PgdID)
                    , SqlHelper.SqlParameter("ClpID", ClpID)
                    , SqlHelper.SqlParameter("PdgID", PdgID)
                    , SqlHelper.SqlParameter("LpmHourInitial", LpmHourInitial)
                    , SqlHelper.SqlParameter("UsrCreateID", UsrCreateID)
                    , SqlHelper.SqlParameter("UsrUpdateID", UsrUpdateID)
                );


            return 0;
        }



        public int FrzCtnObservationsTables_I(FrzCtnLinesProcessCE obj)
        {
            SqlHelper.ExecuteSqlCommand(
                    this,
                    "FrzCtnObservationsTables_I"


                    , SqlHelper.SqlParameter("CttID", obj.CttID)
                    , SqlHelper.SqlParameter("ClpID", obj.ClpID)
                    , SqlHelper.SqlParameter("PdgID", obj.PdgID)
                    , SqlHelper.SqlParameter("CotObservation", obj.CotObservation)
                    , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
                //, SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
                );


            return 0;
        }


        public List<FrzCtnLinesProcessCE> FrzCtnObservationsTables_L(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzCtnObservationsTables_L"
               , SqlHelper.SqlParameter("CttID", obj.CttID)
               //, SqlHelper.SqlParameter("DateProcess", obj.DateProcess)
               , SqlHelper.SqlParameter("TrnID", obj.TrnID)
               //, SqlHelper.SqlParameter("TypeTurn", obj.TypeTurn)
               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)

               );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }


        public FrzCtnLinesProcessCE FrzCtnLinesProcess_Start(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzCtnLinesProcess_Start"
           , SqlHelper.SqlParameter("ClpID", obj.ClpID)
           , SqlHelper.SqlParameter("CecID", obj.CecID)
           , SqlHelper.SqlParameter("CumID", obj.CumID)
           , SqlHelper.SqlParameter("TypeCut", obj.TypeCut)
           , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
           , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
           , SqlHelper.SqlParameter("TypeSolution", obj.TypeSolution)
           , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
           , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
           , SqlHelper.SqlParameter("PchDateStart", obj.PchDateStart)
           , SqlHelper.SqlParameter("PchPeriodo", obj.PchPeriodo)
           , SqlHelper.SqlParameter("TypeAccordance", obj.TypeAccordance)
           , SqlHelper.SqlParameter("ReasonNonConformity", obj.ReasonNonConformity)
           );
            

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).FirstOrDefault();
        }


        public FrzCtnLinesProcessCE FrzCtnLinesProcess_End(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzCtnLinesProcess_End"
           // , SqlHelper.SqlParameter("PchID", obj.PchID)
           , SqlHelper.SqlParameter("ClpID", obj.ClpID)
           , SqlHelper.SqlParameter("CecID", obj.CecID)
           , SqlHelper.SqlParameter("CumID", obj.CumID)
           , SqlHelper.SqlParameter("TypeCut", obj.TypeCut)
           , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
           , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
           , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
           , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)

           );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).FirstOrDefault();
        }


        public FrzCtnLinesProcessCE FrzCtnLinesProcessEnd(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzCtnLinesProcessEnd"
           , SqlHelper.SqlParameter("ClpID", obj.ClpID)
           , SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)

           );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).FirstOrDefault();
        }


        public FrzCtnLinesProcessCE FrzCtnLinesProcessEnd_L(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this

           , "FrzCtnLinesProcessEnd_L"
           , SqlHelper.SqlParameter("ClpID", obj.ClpID)

           );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).FirstOrDefault();
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfigHour_L(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
           , "FrzCtnLinesProcessConfigHour_L"
           , SqlHelper.SqlParameter("ClpID", obj.ClpID)

           );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfInitial_L(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
           , "FrzCtnLinesProcessConfInitial_L"
           , SqlHelper.SqlParameter("ClpID", obj.ClpID)

           );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }

        public List<FrzCtnLinesProcessCE> FrzCtnLinesProcessConfigHour_Lst(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
           , "FrzCtnLinesProcessConfigHour_Lst"
           , SqlHelper.SqlParameter("ClpID", obj.ClpID)

           );

            return ObjContext.Translate<FrzCtnLinesProcessCE>(reader).ToList();
        }

        public List<FrzProductionLineCE> FrzCtnListLines_LinesCreated(FrzCtnLinesProcessCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "FrzProductionLine_L"
               //, SqlHelper.SqlParameter("NtpID", obj.NtpID)               
               //, SqlHelper.SqlParameter("TrnID", obj.TrnID)

               , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive));

            return ObjContext.Translate<FrzProductionLineCE>(reader).ToList();
        }

        public async Task<FrzDollTableCE> getDataLine(FrzCtnLinesProcessCE obj)
        {
            var reader = await Task.Run(() =>
                SqlHelper.ExecuteDataReader(
               this
               , "FrzProductionLine_getData"
               //, SqlHelper.SqlParameter("NtpID", obj.NtpID)               
               //, SqlHelper.SqlParameter("TrnID", obj.TrnID)

               , SqlHelper.SqlParameter("ClpID", obj.ClpID)));
            try
            {
                using (reader)
                {
                    return ObjContext.Translate<FrzDollTableCE>(reader).FirstOrDefault();
                }
            }
            finally
            {
                // Asegurarse de cerrar el reader en caso de excepción
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close();
                }
            }

        }
    }
}
