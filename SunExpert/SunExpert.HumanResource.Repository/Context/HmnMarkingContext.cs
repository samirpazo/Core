using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using iTextSharp.text;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace SunExpert.HumanResource.Repository
{
    public partial class HumanResourceContext
    {

        public DataTableAdapter HmnMarking_P(DataTableRequest dtr)
        {
            var filter = dtr.GetFilter<HmnMarkingFilter>();

            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "HmnMarking_P",
                    SqlHelper.SqlParameter("length", dtr.length),
                    SqlHelper.SqlParameter("Start", dtr.start),
                    SqlHelper.SqlParameter("Column", dtr.orderColumn),
                    SqlHelper.SqlParameter("Dir", dtr.orderDir),
                    SqlHelper.SqlParameter("Search", dtr.searchText)
                   , SqlHelper.SqlParameter("MrkDateEntry", filter.MrkDateEntry)
                   , SqlHelper.SqlParameter("MrkDateExit", filter.MrkDateExit)
                   , SqlHelper.SqlParameter("CmpID", filter.CmpID)
                   , SqlHelper.SqlParameter("TypePayroll", filter.TypePayroll)
                   , SqlHelper.SqlParameter("AreID", filter.AreID)
                   , SqlHelper.SqlParameter("GngID", filter.GngID)
                   , SqlHelper.SqlParameter("TypeTurn", filter.TypeTurn)
                   , SqlHelper.SqlParameter("PrsDocumentNumber", filter.PrsDocumentNumber)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<HmnMarkingCE> list = ObjContext.Translate<HmnMarkingCE>(reader).ToList();
            DataTableAdapter dta = new DataTableAdapter(dtr.draw, list, rt);
            return dta;


        }

        public HmnMarking HmnMarking_Duplicate(HmnMarking obj)
        {

            SqlHelper.ExecuteSqlCommand(this
                , "HmnMarking_Duplicate"
                , SqlHelper.SqlParameter("MrkID", obj.MrkID)
            );

            return obj;
        }
        public bool HmnMarking_insertMarkingFromBiometric(int workerID, System.DateTime datetime, string ipaddress)
        {
            SqlHelper.ExecuteSqlCommand(this
                , "HmnMarking_InsertFromBiometric"
                , SqlHelper.SqlParameter("WkrID", workerID)
                , SqlHelper.SqlParameter("Datetime", datetime)
                , SqlHelper.SqlParameter("IP", ipaddress)
            );
            return true;
        }
        public List<HmnMarkingCE> HmnMarking_VerificationMarking(HmnMarkingFilter dr)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_VerificationMarking"
                , SqlHelper.SqlParameter("MrkDateEntry", dr.MrkDateEntry)
                , SqlHelper.SqlParameter("MrkDateExit", dr.MrkDateExit)
                , SqlHelper.SqlParameter("WkrID", dr.WkrID)
            );

            List<HmnMarkingCE> list = ObjContext.Translate<HmnMarkingCE>(reader).ToList();
            return list;
        }
        public DataTable HmnMarking_CalculateStatus(HmnMarkingFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnMarking_CalculateStatus"
                    , SqlHelper.SqlParameter("MrkDateEntry", filter.MrkDateEntry)
                    , SqlHelper.SqlParameter("MrkDateExit", filter.MrkDateExit)
                    , SqlHelper.SqlParameter("WkrID", filter.WkrID)
                    , SqlHelper.SqlParameter("CmpID", filter.CmpID)
                    , SqlHelper.SqlParameter("TypePayroll", filter.TypePayroll)
                    , SqlHelper.SqlParameter("AreID", filter.AreID)
                    , SqlHelper.SqlParameter("GngID", filter.GngID)
                    , SqlHelper.SqlParameter("TypeTurn", filter.TypeTurn)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable HmnMarking_DialingQuery(HmnMarkingFilter filter)
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnMarking_DialingQuery"
                    , SqlHelper.SqlParameter("InitDate", filter.MrkDateEntry)
                    , SqlHelper.SqlParameter("EndDate", filter.MrkDateExit)
                    , SqlHelper.SqlParameter("WkrID", filter.WkrID)
                    , SqlHelper.SqlParameter("CmpID", filter.CmpID)
                    , SqlHelper.SqlParameter("TypePayroll", filter.TypePayroll)
                    , SqlHelper.SqlParameter("AreID", filter.AreID)
                    , SqlHelper.SqlParameter("GngID", filter.GngID)
                    , SqlHelper.SqlParameter("TypeTurn", filter.TypeTurn)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataTable HmnMarking_ListTimeTabMarking(int WkrID, string MrkMarking)
        {
            //
            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnMarking_ListTimeTabMarking"
                    , SqlHelper.SqlParameter("WkrID", WkrID)
                    , SqlHelper.SqlParameter("MrkMarking", MrkMarking)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }
        public DataRow HmnMarking_SearchVacationByWorker(int WkrID, string MrkMarking)
        {
            //
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_SearchVacationByWorker"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("MrkMarking", MrkMarking)
            );

            DataTable dt = new DataTable();
            dt.Load(reader);

            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            else
                return null;
        }

        public DataTable HmnMarking_ScheduleDate(int WkrID, string MrkMarking)
        {
            //
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_ScheduleDate"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("MrkMarking", MrkMarking)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public bool HmnMarking_ExistState(int WkrID, DateTime iniInterval, DateTime endInterval, string MrkStatus, byte? MrkIncidence, byte? mode, int MrkID, DateTime MrkDateTime)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_ExistState"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("iniInterval", iniInterval)
                , SqlHelper.SqlParameter("endInterval", endInterval)
                , SqlHelper.SqlParameter("MrkStatus", MrkStatus)
                , SqlHelper.SqlParameter("MrkIncidence", MrkIncidence)
                , SqlHelper.SqlParameter("mode", mode)
                , SqlHelper.SqlParameter("MrkID", MrkID)
                , SqlHelper.SqlParameter("MrkDateTime", MrkDateTime)
            );

            DataTable dt = new DataTable();
            dt.Load(reader);
            return dt.Rows.Count > 0;
        }

        public DataTable HmnMarking_statusLastMarking(int WkrID, string MrkMarking, string MrkTime, string TSQL)
        {
            //EstadoUltimoM
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_LatestStatusM"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("MrkMarking", MrkMarking)
                , SqlHelper.SqlParameter("MrkTime", MrkTime)
                , SqlHelper.SqlParameter("TSQL", TSQL)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable HmnMarking_WorkerShedule(int WshID)
        {
            //spConsultWorkingHours
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_ConsultWorkingHours"
                , SqlHelper.SqlParameter("WshID", WshID)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable HmnMarking_HNGetShiftByDayOff(DateTime DateTimeMark, int ScheduleID, string MrkIncidence, int ScheduleWkrID, byte? MrkRange)
        {
            //HorarioNormal_GetTurnoByDiaLibre
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_GetShiftByDay"
                , SqlHelper.SqlParameter("DateTimeMark", DateTimeMark)
                , SqlHelper.SqlParameter("codShedule", ScheduleID)
                , SqlHelper.SqlParameter("MrkIncidence", MrkIncidence)
                , SqlHelper.SqlParameter("codSheduleWorker", ScheduleWkrID)
                , SqlHelper.SqlParameter("range", MrkRange)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public string HmnMarking_statusMarking(int WkrID, int? numMark)
        {
            //EstadoMarcacion
            var reader = SqlHelper.ExecuteDataReader(
                this,
                "HmnMarking_StatusMarking",
                SqlHelper.SqlParameter("WkrID", WkrID),
                SqlHelper.SqlParameter("numMark", (object)numMark ?? DBNull.Value)
            );

            using (reader)
            {
                DataTable dt = new DataTable();
                dt.Load(reader);
                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                    return dt.Rows[0][0].ToString();
                else
                    return null;
            }
        }

        public DataTable HmnMarking_GetShiftByDay(DateTime DateTimeMark, int codShedule, string MrkIncidence, int codSheduleWorker, byte? range)
        {
            //HorarioNormal_GetTurnoByDia
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_GetShiftByDay"
                , SqlHelper.SqlParameter("DateTimeMark", DateTimeMark)
                , SqlHelper.SqlParameter("codShedule", codShedule)
                , SqlHelper.SqlParameter("MrkIncidence", MrkIncidence)
                , SqlHelper.SqlParameter("codSheduleWorker", codSheduleWorker)
                , SqlHelper.SqlParameter("range", range)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable HmnMarking_searchMissingJustifiedWorker(int WkrID, string MrkMarking, short PermissionID)
        {
            //BuscarFaltaJustificadaByTrabajador
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_searchMissingJustifiedWorker"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("MrkMarking", MrkMarking)
                , SqlHelper.SqlParameter("PermissionID", PermissionID)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable HmnMarking_SearchPermissionMarking(int WkrID, DateTime dtOfficialEntry, DateTime dtOfficialEnd)
        {
            //BuscaPermisoMarcacion
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_SearchPermissionMarking"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("dtOfficialEntry", dtOfficialEntry)
                , SqlHelper.SqlParameter("dtOfficialEnd", dtOfficialEnd)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable HmnMarking_StatusLastP(int WkrID, DateTime dtDateTimeMark)
        {
            //EstadoUltimoP
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_StatusLastP"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("dtDateTimeMark", dtDateTimeMark)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public int HmnMarking_EndPermisoIntervaloSecond(int WkrID, DateTime dtOfficialEntry, DateTime dtOfficialEnd, string TmpSQL)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_EndPermisoIntervaloSecond"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("dtOfficialEntry", dtOfficialEntry)
                , SqlHelper.SqlParameter("dtOfficialEnd", dtOfficialEnd)
                , SqlHelper.SqlParameter("TmpSQL", TmpSQL)
            );

            DataTable dt = new DataTable();
            dt.Load(reader);
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        public DataTable HmnMarking_HolidayNL(string date)
        {
            //DiaFeriadoNL
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_HolidayNL"
                , SqlHelper.SqlParameter("Date", date)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataTable HmnMarking_DayHoliday(string month, string day, string year)
        {
            //DiaFeriado
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_DayHoliday"
                , SqlHelper.SqlParameter("month", month)
                , SqlHelper.SqlParameter("day", day)
                , SqlHelper.SqlParameter("year", year)
            );

            DataTable rt = new DataTable();
            rt.Load(reader);
            return rt;
        }

        public DataRow HmnMarking_statusHL(int WkrID, string date, string time, string tmpSql)
        {
            //estadoHL
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_statusHL"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("date", date)
                , SqlHelper.SqlParameter("time", time)
                , SqlHelper.SqlParameter("tmpSql", tmpSql)
            );

            DataTable dt = new DataTable();
            dt.Load(reader);

            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            else
                return null;
        }

        public HmnMarkingCE HmnMarking_Update(HmnMarkingCE obj)
        {
            SqlHelper.ExecuteSqlCommand(this,
                "HmnMarking_Update",
                SqlHelper.SqlParameter("MrkID", obj.MrkID),
                SqlHelper.SqlParameter("BieID", obj.BieID),
                SqlHelper.SqlParameter("MrkMarking", obj.MrkMarking),
                SqlHelper.SqlParameter("WkrID", obj.WkrID),
                SqlHelper.SqlParameter("MrkIncidence", obj.MrkIncidence),
                SqlHelper.SqlParameter("MrkType", obj.MrkType),
                SqlHelper.SqlParameter("MrkStatusMarking", obj.MrkStatusMarking),
                SqlHelper.SqlParameter("MrkObservation", obj.MrkObservation),
                SqlHelper.SqlParameter("UsrID", obj.UsrID),
                SqlHelper.SqlParameter("MrkOfficialEntry", obj.MrkOfficialEntry),
                SqlHelper.SqlParameter("MrkOfficialExit", obj.MrkOfficialExit),
                SqlHelper.SqlParameter("MrkOfficialRefreshment", obj.MrkOfficialRefreshment),
                SqlHelper.SqlParameter("MrkDawn", obj.MrkDawn),
                SqlHelper.SqlParameter("MrkShift", obj.MrkShift),
                SqlHelper.SqlParameter("MrkRange", obj.MrkRange),
                SqlHelper.SqlParameter("MrkEarly", (object)obj.MrkEarly ?? DBNull.Value),
                SqlHelper.SqlParameter("MrkTardiness", (object)obj.MrkTardiness ?? DBNull.Value),
                SqlHelper.SqlParameter("MrkStatus", obj.MrkStatus),
                SqlHelper.SqlParameter("UsrUpdateID", obj.UsrUpdateID)
            );

            return obj;
        }

        public List<HmnMarkingCE> HmnMarking_GetMarkingByWorkerAndDate(int WkrID, DateTime StarTime, DateTime EndDate)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "HmnMarking_GetMarkingByWorkerAndDate"
                , SqlHelper.SqlParameter("WkrID", WkrID)
                , SqlHelper.SqlParameter("StarTime", StarTime)
                , SqlHelper.SqlParameter("EndDate", EndDate)
                //, SqlHelper.SqlParameter("requestID", requestID)
            );
            List<HmnMarkingCE> list = ObjContext.Translate<HmnMarkingCE>(reader).ToList();
            return list;
        }

        public HmnMarkingCE HmnMarking_I(HmnMarkingInsertCE obj)
        {

            var reader = SqlHelper.ExecuteDataReader(this
               , "HmnMarking_InsertFromBiometric"
               , SqlHelper.SqlParameter("WkrID", obj.WkrID)
               , SqlHelper.SqlParameter("Datetime", obj.MrkMarking)
               , SqlHelper.SqlParameter("INOUT", obj.MrkIncidence)
               , SqlHelper.SqlParameter("IP", obj.Ip)
               , SqlHelper.SqlParameter("MrkObservation", obj.MrkObservation)
               , SqlHelper.SqlParameter("UsrCreateID", obj.UsrCreateID)
           );

            HmnMarkingCE rt = ObjContext.Translate<HmnMarkingCE>(reader).FirstOrDefault();
            return rt;
        }
    }
}
