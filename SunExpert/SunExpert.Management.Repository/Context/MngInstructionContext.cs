using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.Management.Domain;

namespace SunExpert.Management.Repository
{
    public partial class ManagementContext
    {
        #region MngInstruction
        public DataTable MngInstructionByWorkerReport(MngInstructionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngInstruction_ByWorkerR"

                               // , SqlHelper.SqlParameter("AreID", obj.AreID)
                               //    , SqlHelper.SqlParameter("IsbID", obj.IsbID)
                               , SqlHelper.SqlParameter("BeginDate", obj.InsDate)
                , SqlHelper.SqlParameter("EndDate", obj.InsDateEnd)
           //  , SqlHelper.SqlParameter("CtrStatus", obj.CtrStatus)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public MngInstructionCE MngInstructionCERecord(MngInstructionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngInstructionCE_S"
                , SqlHelper.SqlParameter("InsID", obj.InsID)
            );


            return ObjContext.Translate<MngInstructionCE>(reader).FirstOrDefault();
        }
        public DataTableAdapter MngInstructionCEByInstructorPagination(DataTableRequest dt)
        {
            MngInstructionCE obj = dt.GetFilter<MngInstructionCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngInstructionCE_InstructorP"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("IsbID", obj.IsbID)
                , SqlHelper.SqlParameter("BeginDate", obj.InsDate)
                , SqlHelper.SqlParameter("EndDate", obj.InsDateEnd) 
                , SqlHelper.SqlParameter("TypeInstruction", obj.TypeInstruction) 

            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngInstructionCE> list = ObjContext.Translate<MngInstructionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        public DataTableAdapter MngInstructionCEByAttendancePagination(DataTableRequest dt)
        {
            MngInstructionCE obj = dt.GetFilter<MngInstructionCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "MngInstructionCE_AttendanceP"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                , SqlHelper.SqlParameter("IsbID", obj.IsbID)
                , SqlHelper.SqlParameter("BeginDate", obj.InsDate)
                , SqlHelper.SqlParameter("EndDate", obj.InsDateEnd)

                         , SqlHelper.SqlParameter("CtrStatus", obj.CtrStatus)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngInstructionCE> list = ObjContext.Translate<MngInstructionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion

        public DataTableAdapter InstructionPagination(DataTableRequest dt)
        {
            MngInstructionCE obj = dt.GetFilter<MngInstructionCE>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "MngInstruction_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("AreID", obj.AreID)
                //, SqlHelper.SqlParameter("IsbID", obj.IsbID)
                , SqlHelper.SqlParameter("BeginDate", obj.InsDate)
                , SqlHelper.SqlParameter("EndDate", obj.InsDateEnd)
            //, SqlHelper.SqlParameter("CtrStatus", obj.CtrStatus)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngInstructionCE> list = ObjContext.Translate<MngInstructionCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }

        public MngInstruction MngInstruction_S(string PrsDocumentNumber, DateTime? InsDate, DateTime? xxInsDate)
        {

            var reader = SqlHelper.ExecuteDataReader(
                this
                , "MngInstruction_S"
                , SqlHelper.SqlParameter("PrsDocumentNumber", PrsDocumentNumber)
                , SqlHelper.SqlParameter("InsDate", InsDate)
                , SqlHelper.SqlParameter("xxInsDate", xxInsDate)
            );
            //var data = ObjContext.Translate<MngInstruction>(reader).ToList();          
            MngInstruction r = ObjContext.Translate<MngInstruction>(reader).FirstOrDefault();

            return r;
        }

        #region Reportes
        public DataTable MngInstructionByAttendanceReport(MngInstructionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngInstructionCE_AttendanceR"

                , SqlHelper.SqlParameter("AreID", obj.AreID)
                    , SqlHelper.SqlParameter("IsbID", obj.IsbID)
                               , SqlHelper.SqlParameter("BeginDate", obj.InsDate)
                , SqlHelper.SqlParameter("EndDate", obj.InsDateEnd)
                , SqlHelper.SqlParameter("CtrStatus", obj.CtrStatus)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable MngInstructionByInstructorReport(MngInstructionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngInstructionCE_InstructorR"

                , SqlHelper.SqlParameter("AreID", obj.AreID)
                    , SqlHelper.SqlParameter("IsbID", obj.IsbID)
                             , SqlHelper.SqlParameter("BeginDate", obj.InsDate)
                , SqlHelper.SqlParameter("EndDate", obj.InsDateEnd)
           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable MngInstructionAttendanceByInstructionReport(MngInstructionCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "MngInstructionAttendanceCE_InstructionR"
               , SqlHelper.SqlParameter("InsID", obj.InsID)

           );
            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        #endregion

        #region MngInstructionInstructor
        public DataTableAdapter MngInstructionInstructorCEByInstructionPagination(DataTableRequest dt)
        {
            MngInstructionCE obj = dt.GetFilter<MngInstructionCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngInstructionInstructorCE_InstructionP"
                , SqlHelper.SqlParameter("InsID", obj.InsID)
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngInstructionInstructorCE> list = ObjContext.Translate<MngInstructionInstructorCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }
        #endregion

        #region MngInstructionAttendance
        public DataTableAdapter MngInstructionAttendanceCEByInstructionPagination(DataTableRequest dt)
        {
            MngInstructionCE obj = dt.GetFilter<MngInstructionCE>();
            var reader = SqlHelper.ExecuteDataReader(this
                , "MngInstructionAttendanceCE_InstructionP"
                , SqlHelper.SqlParameter("InsID", obj.InsID)
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("IasDate", obj.IasDate)
                , SqlHelper.SqlParameter("PrsDocumentNumber", obj.PrsDocumentNumber)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<MngInstructionAttendanceCE> list = ObjContext.Translate<MngInstructionAttendanceCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);

            return dta;
        }

        public List<MngInstructionAttendanceCE> MngInstructionAttendancePagination_L(int IinID, string PrsDocumentNumber, DateTime IasDate)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "MngInstructionAttendanceCE_InstructionP_List"
                    , SqlHelper.SqlParameter("IinID", IinID)
                    , SqlHelper.SqlParameter("IasDate", IasDate)
                    , SqlHelper.SqlParameter("PrsDocumentNumber", PrsDocumentNumber)
                );

            List<MngInstructionAttendanceCE> list = ObjContext.Translate<MngInstructionAttendanceCE>(reader).ToList();

            return list;
        }
        
        public List<MngInstructionAttendanceInductionCE> MngInstructionAttendancePagination_I(string PrsDocumentNumber, int type)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "MngInstructionAttendanceCE_InstructionP_I"
                    , SqlHelper.SqlParameter("PrsDocumentNumber", PrsDocumentNumber)
                    , SqlHelper.SqlParameter("Type", type)
                );

            List<MngInstructionAttendanceInductionCE> list = ObjContext.Translate<MngInstructionAttendanceInductionCE>(reader).ToList();

            return list;
        }
        #endregion

        public List<MngInstructionCenterCostCE> GenCenterCost()
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenCenterCost"
                );

            List<MngInstructionCenterCostCE> list = ObjContext.Translate<MngInstructionCenterCostCE>(reader).ToList();

            return list;
        }
    }
}
