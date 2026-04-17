using SunExpert.Helper.Service;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Data;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        public string HmnMarking_SearchPermissionMarking(
            int WkrID,
            string Day,
            DateTime dayTimeMark,
            DateTime dtOfficialEntry,
            DateTime dtOfficialEnd,
            string Incidence,
            int vToleranceE
        )
        {
            int num = 0;
            bool flag = false;

            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    DataTable tables = uow.HumanResourceRepository.HmnMarking_SearchPermissionMarking(WkrID, dtOfficialEntry, dtOfficialEnd);

                    if (tables != null && tables.Rows.Count > 0)
                    {
                        DataRow firstRow = tables.Rows[0];
                        DateTime scopeBegin = DateTime.ParseExact(firstRow["ScopeBegin"].ToString(), "yyyyMMdd", null);
                        DateTime scopeEnd = DateTime.ParseExact(firstRow["ScopeEnd"].ToString(), "yyyyMMdd", null);
                        DateTime DayMarking = DateTime.ParseExact(Day, "yyyyMMdd", null);

                        TimeSpan span = DayMarking - scopeBegin;
                        TimeSpan span2 = DayMarking - scopeEnd;
                        flag = (span.TotalDays >= 0) && (span2.TotalDays <= 0);

                        IntervalExists = false;

                        for (int i = 0; i < tables.Rows.Count; i++)
                        {
                            DataRow row = tables.Rows[i];
                            num = int.Parse(row["TypeIncident"].ToString());
                            string TimeEntry = row["TimeE"].ToString();
                            string TimeExit = row["TimeS"].ToString();

                            if (num == 3)
                                IntervalExists = true;

                            DiscountPermission = row["discount"].ToString() == "1" ? false : true;

                            if (num == 4 && flag)
                                return "FP";
                            if (num == 6 && flag)
                                return "VA";

                            switch (Incidence)
                            {
                                case "00":
                                    DateTime time4, time5, time6;
                                    if (num == 3)
                                    {
                                        time4 = DateTime.ParseExact(Day + " " + TimeEntry, "yyyyMMdd HH:mm:ss", null);
                                        time5 = DateTime.ParseExact(Day + " " + TimeExit, "yyyyMMdd HH:mm:ss", null);
                                    }
                                    else
                                    {
                                        time4 = DateTime.ParseExact(Day + " " + TimeEntry, "yyyyMMdd HH:mm:ss", null);
                                        time5 = dtOfficialEntry;
                                    }

                                    time6 = dayTimeMark;
                                    TimeSpan span3 = time5 - time4;

                                    if (num == 5 && span3.TotalMinutes < 0)
                                    {
                                        EPermit = DateTime.ParseExact(TimeEntry, "HH:mm:ss", null);
                                        permit = EPermit;
                                    }

                                    if (num == 1 && span3.TotalMinutes < 0)
                                    {
                                        EPermit = DateTime.ParseExact(TimeEntry, "HH:mm:ss", null);
                                        permit = EPermit;

                                        if (Util.DifFec("n", time4, time6) <= vToleranceE)
                                            return "EP";

                                        return "TP";
                                    }

                                    if (num == 3)
                                        span = time6 - time4;

                                    TimeSpan span4 = time6 - time5;
                                    if (span.TotalMinutes < 0 || span4.TotalMinutes > 0)
                                        break;

                                    SPermit = DateTime.ParseExact(TimeExit, "HH:mm:ss", null);
                                    permit = SPermit;

                                    span = time6 - time5;
                                    if (span.TotalMinutes <= vToleranceE)
                                        return "EP";

                                    return "TP";

                                case "01":
                                    DateTime t4, t5, t6;
                                    if (num == 3)
                                    {
                                        t4 = DateTime.ParseExact(Day + " " + TimeEntry, "yyyyMMdd HH:mm:ss", null);
                                        t5 = DateTime.ParseExact(Day + " " + TimeExit, "yyyyMMdd HH:mm:ss", null);
                                    }
                                    else
                                    {
                                        t4 = DateTime.ParseExact(Day + " " + TimeExit, "yyyyMMdd HH:mm:ss", null);
                                        t5 = dtOfficialEnd;
                                    }

                                    t6 = dayTimeMark;

                                    if (num == 2 && Util.DifFec("n", t4, t5) > 0 && Util.DifFec("n", t4, t6) >= 0)
                                    {
                                        SPermit = DateTime.ParseExact(TimeExit, "HH:mm:ss", null);
                                        permit = SPermit;
                                        return "SP";
                                    }

                                    if (num == 3 && Util.DifFec("n", t4, t6) >= 0 && Util.DifFec("n", t5, t6) <= 0)
                                    {
                                        SPermit = DateTime.ParseExact(TimeEntry, "HH:mm:ss", null);
                                        permit = SPermit;
                                        return "SP";
                                    }

                                    break;
                            }

                            if (num == 5 && flag)
                                return "PR";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }

            return "";
        }

        private string HmnMarking_PermitInterval(
            int WkrID,
            DateTime dtDateTimeMark,
            string Incidence,
            int ToleranceE,
            string timeEndRefreshments,
            DateTime dEntry,
            DateTime dExit,
            int modeTardiness,
            int? numMarc
        )
        {
            string str = Incidence == "00" ? "IE" : "IS";
            bool flag = false;

            // Busca los permisos de intervalo para el trabajador en el rango de fechas
            DataTable table2;
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                table2 = uow.HumanResourceRepository.HmnMarking_SearchPermissionMarking(WkrID, dEntry, dExit);
            }
            if (table2 == null || table2.Rows.Count == 0)
                return "";

            for (int i = 0; i < table2.Rows.Count; i++)
            {
                permit = DateTime.MinValue;
                DataRow row = table2.Rows[i];

                // Parse de horas
                DateTime time = DateTime.ParseExact(dtDateTimeMark.ToString("yyyyMMdd") + " " + row["TimeS"].ToString(), "yyyyMMdd HH:mm:ss", null);
                DateTime time2 = DateTime.ParseExact(dtDateTimeMark.ToString("yyyyMMdd") + " " + row["TimeE"].ToString(), "yyyyMMdd HH:mm:ss", null);

                if (time2 > time)
                {
                    flag = true;
                    if (time2 > dtDateTimeMark)
                    {
                        time = DateTime.ParseExact(dtDateTimeMark.ToString("yyyyMMdd") + " 23:59:59", "yyyyMMdd HH:mm:ss", null);
                    }
                    else
                    {
                        time2 = DateTime.ParseExact(dtDateTimeMark.ToString("yyyyMMdd") + " 00:00:00", "yyyyMMdd HH:mm:ss", null);
                    }
                }

                int num = int.Parse(row["TypeIncident"].ToString());

                switch (Incidence)
                {
                    case "00":
                        // Buscar último estado de permit
                        DataTable tables;
                        using (IHumanResourceUoW uow = GetUoWInstance())
                        {
                            tables = uow.HumanResourceRepository.HmnMarking_StatusLastP(WkrID, dtDateTimeMark);
                        }
                        if (tables.Rows.Count > 0 && tables.Rows[0]["MrkStatusMarking"].ToString() == "SI" && num == 3)
                        {
                            DateTime time3 = time.AddMinutes(ToleranceE);
                            if (time2 < dtDateTimeMark)
                            {
                                permit = time;
                                if (time2 <= dtDateTimeMark && time3 >= dtDateTimeMark)
                                {
                                    str = "EI";
                                    _tardiness = "";
                                }
                                else
                                {
                                    str = "TI";
                                    int hour = time.Hour;
                                    int m = time.Minute + (modeTardiness == 1 ? 0 : ToleranceE);
                                    // FormatoHora y SumaTiempos deben estar implementados en tu clase
                                    DateTime tardanzaTime = DateTime.ParseExact(SumTimes(hour, m, 0), "HH:mm:ss", null);
                                    _tardiness = FormatTime(tardanzaTime, dtDateTimeMark);
                                }
                            }
                        }
                        break;

                    case "01":
                        DateTime time4 = time;
                        DateTime time5 = dtDateTimeMark;
                        string tmps = "";
                        if (numMarc.HasValue)
                        {
                            // En el original, la condición es != pero el comentario dice =
                            tmps = $" AND MrkID = {numMarc.Value}";
                        }
                        int num5;
                        using (IHumanResourceUoW uow = GetUoWInstance())
                        {
                            num5 = uow.HumanResourceRepository.HmnMarking_EndPermisoIntervaloSecond(WkrID, dEntry, dExit, tmps);
                        }
                        if (((time4 > time5 || flag) && num5 == i) && num == 3)
                        {
                            if (time2 >= dtDateTimeMark)
                            {
                                permit = time2;
                                str = "SI";
                            }
                            else
                            {
                                str = "Ix";
                                if (!string.IsNullOrEmpty(timeEndRefreshments))
                                {
                                    DateTime time6 = DateTime.ParseExact(timeEndRefreshments, "yyyyMMdd HH:mm:ss", null);
                                    if (Util.DifFec("n", time6, dtDateTimeMark) >= 0)
                                    {
                                        str = "";
                                    }
                                }
                            }
                        }
                        break;
                }

                if (str == "SI" || str == "EI")
                    return str;
            }
            return str;
        }

        private string HmnMarking_searchMissingJustifiedWorker(int WkrID, string date, short PermissionID)
        {
            string result = null;
            string code = null;

            // Asignar el código según el idPermiso
            switch (PermissionID)
            {
                case 15:
                    code = "FM";
                    break;
                case 21:
                    code = "FG";
                    break;
                case 22:
                    code = "FS";
                    break;
                case 17:
                    code = "FC";
                    break;
                default:
                    code = null;
                    break;
            }

            if (code == null)
                return null;

            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    DataTable table2 = uow.HumanResourceRepository.HmnMarking_searchMissingJustifiedWorker(WkrID, date, PermissionID);

                    if (table2 != null && table2.Rows.Count > 0)
                        result = code;
                }
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }

            return result;
        }
        private string HmnMarking_SearchVacationByWorker(int WkrID, string MrkMarking)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    DataRow dtVacation = uow.HumanResourceRepository.HmnMarking_SearchVacationByWorker(WkrID, MrkMarking);
                    if (dtVacation != null)
                    {
                        return "VA";
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return string.Empty;
        }
        private string sSearchVacationByWorker(int WkrID, string MrkMarking)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    DataRow dtVacation = uow.HumanResourceRepository.HmnMarking_SearchVacationByWorker(WkrID, MrkMarking);
                    if (dtVacation != null)
                    {
                        return "VA";
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return string.Empty;
        }
    }
}
