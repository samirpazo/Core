using SunExpert.Helper.Service;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        private DataTable HmnMarking_ScheduleOfMarking(
            int WkrID,
            string MrkMarking,
            string MrkTime,
            string MrkIncidence,
            int codShedule,
            int datamode,
            int codSheduleWorker,
            int range
        )

        {
            DataTable result = null;
            try
            {
                DateTime DateTimeMark = DateTime.ParseExact(MrkMarking + " " + MrkTime, "yyyyMMdd HH:mm:ss", null);

                DataTable dt;
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    // Ajusta el nombre del método según tu implementación real
                    dt = uow.HumanResourceRepository.HmnMarking_GetShiftByDay(
                        DateTimeMark, codShedule, MrkIncidence, codSheduleWorker, 0
                    );
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    string DateStartTime = dr["TimeIn"].ToString();
                    _dateDayShift = DateTime.ParseExact(DateStartTime.Substring(0, 8), "yyyyMMdd", null);
                    int iDay = (int)_dateDayShift.DayOfWeek;
                    if (iDay == 0)
                        iDay = 7;
                    _rango = iDay;
                }
                result = dt;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
            return result;
        }
        private DataTable HmnMarking_ScheduleScheduleTurn(
            int WkrID,
            string MrkMarking,
            string MrkTime,
            string MrkIncidence,
            int codShedule,
            int datamode
        )
        {
            DataTable result = null;
            try
            {
                DateTime DateTimeMark = DateTime.ParseExact(MrkMarking + " " + MrkTime, "yyyyMMdd HH:mm:ss", null);

                DataTable dt = null;

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    string DateStartTime = dr["SheduleIn"].ToString();
                    _dateDayShift = DateTime.ParseExact(DateStartTime.Substring(0, 8), "yyyyMMdd", null);
                    int iDay = (int)_dateDayShift.DayOfWeek;
                    if (iDay == 0)
                        iDay = 7;
                    _rango = iDay;

                    DateTime dtIniIntervalTime = DateTime.ParseExact(dr["BeginInterval"].ToString(), "yyyyMMdd HH:mm:ss", null);
                    DateTime dtEndTimeInterval = DateTime.ParseExact(dr["EndInterval"].ToString(), "yyyyMMdd HH:mm:ss", null);

                    if (dtIniIntervalTime <= DateTimeMark && dtEndTimeInterval >= DateTimeMark)
                    {
                        _dawn = dr["Dawn"].ToString() == "1";
                        _rango = iDay;
                        _mMarkedShift = int.Parse(dr["Shift"].ToString());
                    }
                }
                result = dt;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
            return result;
        }
        private string MarkingStatusFreeShedule(int WkrID, string MrkMarking, string MrkTime, string MrkIncidence, int SwrID)
        {
            DataTable dtSheduleWorkerData = null;
            string str = "";
            int TimeTardinessRefrigeration = 0;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    _dawn = false;

                    string str2 = LastStateHl(WkrID, MrkMarking, MrkTime, _NumMarking);
                    dtSheduleWorkerData = uow.HumanResourceRepository.HmnMarking_WorkerShedule(SwrID);

                    DataRow drSchedule = dtSheduleWorkerData.Rows[0];
                    int ConsiderRefreshment = string.IsNullOrEmpty(drSchedule["refConsider"].ToString()) ? 0 : int.Parse(drSchedule["refConsider"].ToString());
                    int ScheduleWkrID = string.IsNullOrEmpty(drSchedule["SdwID"].ToString()) ? 0 : int.Parse(drSchedule["SdwID"].ToString());

                    DateTime DateTimeMark = DateTime.ParseExact(MrkMarking + " " + MrkTime, "yyyyMMdd HH:mm:ss", null);

                    DataTable dt = uow.HumanResourceRepository.HmnMarking_HNGetShiftByDayOff(DateTimeMark, ScheduleWkrID, MrkIncidence, ScheduleWkrID, 0);
                    DataRow drFreeSchedule = dt.Rows[0];

                    DateTime? RefreshmentScheduleBegin = string.IsNullOrEmpty(drFreeSchedule["BreakEndTime"].ToString()) ? (DateTime?)null : DateTime.ParseExact(drFreeSchedule["BreakEndTime"].ToString(), "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
                    DateTime? RefreshmentScheduleEnd = string.IsNullOrEmpty(drFreeSchedule["BreakStartTime"].ToString()) ? (DateTime?)null : DateTime.ParseExact(drFreeSchedule["BreakStartTime"].ToString(), "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
                    int TimeRefreshment = string.IsNullOrEmpty(drFreeSchedule["BreakDuration"].ToString()) ? 0 : int.Parse(drFreeSchedule["BreakDuration"].ToString());

                    string strSQL1 = "";
                    if (_NumMarking != 0)
                        strSQL1 = $" AND MrkID != {_NumMarking}";

                    DataTable table3 = uow.HumanResourceRepository.HmnMarking_statusLastMarking(WkrID, MrkMarking, MrkTime, strSQL1);
                    string LastStateMark = (table3 != null && table3.Rows.Count > 0) ? table3.Rows[0]["MrkStatusMarking"].ToString() : "";
                    DateTime? dateTimeLast = (table3 != null && table3.Rows.Count > 0) ? Convert.ToDateTime(table3.Rows[0]["MrkMarking"]) : (DateTime?)null;

                    // Lógica principal
                    if (!string.IsNullOrEmpty(str2))
                    {
                        DateTime MarkingWorker = DateTime.ParseExact(MrkMarking + " " + MrkTime, "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);
                        TimeSpan TimeMarkingWkrID = MarkingWorker.TimeOfDay;
                        TimeSpan snackTimeBegin = RefreshmentScheduleBegin?.TimeOfDay ?? TimeSpan.Zero;
                        TimeSpan snackTimeEnd = RefreshmentScheduleEnd?.TimeOfDay ?? TimeSpan.Zero;

                        if (ConsiderRefreshment == 0 && snackTimeBegin != TimeSpan.Zero && snackTimeEnd != TimeSpan.Zero)
                        {
                            string statusref = MrkIncidence;
                            if (!string.IsNullOrEmpty(statusref))
                            {
                                if (statusref != "00")
                                {
                                    if (statusref == "01") // salida
                                    {
                                        if (TimeMarkingWkrID >= snackTimeBegin && TimeMarkingWkrID <= snackTimeEnd)
                                        {
                                            if (!string.IsNullOrEmpty(LastStateMark) && LastStateMark == "SR")
                                            {
                                                str = "IS";
                                                _officialExit = MrkMarking + " " + MrkTime;
                                                return str;
                                            }
                                            else if (!string.IsNullOrEmpty(LastStateMark) && LastStateMark == "ER")
                                            {
                                                str2 = "IE";
                                                // Ir a Label_00A6
                                                str = "IS";
                                                if (str2 == "EL" || str2 == "IE")
                                                {
                                                    str = "SL";
                                                    _officialExit = MrkMarking + " " + MrkTime;
                                                }
                                                return str;
                                            }
                                            else
                                            {
                                                str = "SR";
                                                _officialExit = MrkMarking + " " + MrkTime;
                                                return str;
                                            }
                                        }
                                        else
                                        {
                                            str2 = "EL";
                                            // Ir a Label_00A6
                                            str = "IS";
                                            if (str2 == "EL" || str2 == "IE")
                                            {
                                                str = "SL";
                                                _officialExit = MrkMarking + " " + MrkTime;
                                            }
                                            return str;
                                        }
                                    }
                                    if (statusref == "02")
                                    {
                                        // Ir a Label_00F0
                                        str = "F";
                                        if (sSearchVacationByWorker(WkrID, MrkMarking) == "VA")
                                            str = "VA";
                                        if (HmnMarking_searchMissingJustifiedWorker(WkrID, MrkMarking, 15) == "FM")
                                            str = "FM";
                                        if (HmnMarking_searchMissingJustifiedWorker(WkrID, MrkMarking, 21) == "FG")
                                            str = "FG";
                                        if (HmnMarking_searchMissingJustifiedWorker(WkrID, MrkMarking, 22) == "FS")
                                            str = "FS";
                                        if (HmnMarking_searchMissingJustifiedWorker(WkrID, MrkMarking, 17) == "FC")
                                            str = "FC";
                                        if (DayHoliday(MrkMarking) == "Feriado")
                                            str = "FE";
                                        _rango = (int)DateTime.ParseExact(MrkMarking, "yyyyMMdd", null).DayOfWeek;
                                        if (_rango == 0)
                                            _rango = 7;
                                        return str;
                                    }
                                    if (statusref == "03")
                                    {
                                        // Ir a Label_0185
                                        return "D";
                                    }
                                }
                                else // entrada
                                {
                                    if (TimeMarkingWkrID <= snackTimeEnd && TimeMarkingWkrID > snackTimeBegin)
                                    {
                                        if (!string.IsNullOrEmpty(LastStateMark) && LastStateMark == "ER")
                                        {
                                            str = "IE";
                                            _officialEntry = MrkMarking + " " + MrkTime;
                                            return str;
                                        }
                                        else if (!string.IsNullOrEmpty(LastStateMark) && LastStateMark == "SL")
                                        {
                                            // Ir a Label_018J
                                            return ProcessLabel018J(MrkIncidence, str2, MrkMarking, MrkTime);
                                        }
                                        else
                                        {
                                            str = "ER";
                                            _officialEntry = MrkMarking + " " + MrkTime;
                                            _timeRecess = TimeRefreshment;
                                            return str;
                                        }
                                    }
                                    else
                                    {
                                        if (LastStateMark == "SL")
                                            return ProcessLabel018J(MrkIncidence, str2, MrkMarking, MrkTime);

                                        if (RefreshmentScheduleEnd.HasValue && RefreshmentScheduleBegin.HasValue &&
                                            Util.DifFec("n", RefreshmentScheduleEnd.Value, MarkingWorker) >= 0 &&
                                            Util.DifFec("n", RefreshmentScheduleEnd.Value, RefreshmentScheduleBegin.Value.AddMinutes(TimeRefreshment)) <= 0)
                                        {
                                            if (dateTimeLast.HasValue &&
                                                Util.DifFec("n", dateTimeLast.Value.AddMinutes(TimeRefreshment), MarkingWorker) > 0)
                                            {
                                                TimeTardinessRefrigeration = (int)Util.DifFec("s", dateTimeLast.Value.AddMinutes(TimeRefreshment), MarkingWorker);
                                                str = "TR";
                                                _tardiness = FormatTime(TimeTardinessRefrigeration);
                                                return str;
                                            }
                                        }
                                        else
                                        {
                                            // Ir a Label_018J
                                            return ProcessLabel018J(MrkIncidence, str2, MrkMarking, MrkTime);
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            // Ir a Label_018J
                            return ProcessLabel018J(MrkIncidence, str2, MrkMarking, MrkTime);
                        }
                    }
                    else
                    {
                        // Ir a Label_018J
                        return ProcessLabel018J(MrkIncidence, str2, MrkMarking, MrkTime);
                    }
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return str;
        }

        private string MarkingStatusFreeSheduleFixed(
            int WkrID,
            string MrkMarking,
            string MrkTime,
            string MrkIncidence,
            string inputfix,
            int durationDay,
            byte datamode,
            int? numMark)
        {
            string str = "";
            string str5 = "";

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    DateTime time = DateTime.ParseExact(MrkMarking + " " + MrkTime, "yyyyMMdd HH:mm:ss", null);
                    int dayOfWeek = (int)time.DayOfWeek;
                    if (dayOfWeek == 0) dayOfWeek = 7;

                    string str2 = "";
                    if (numMark.HasValue)
                        str2 = $" AND MrkID = {numMark.Value}";

                    string resMa = uow.HumanResourceRepository.HmnMarking_statusMarking(WkrID, numMark); // Implementa este método
                    string str4 = resMa ?? "";

                    DateTime time2 = DateTime.ParseExact(MrkMarking + " " + inputfix, "yyyyMMdd HH:mm:ss", null);
                    DateTime time3 = time2.AddHours(durationDay);
                    DateTime time4;

                    _dawn = false;
                    str5 = LastStateHl(WkrID, MrkMarking, MrkTime, _NumMarking);

                    if (datamode == 2)
                    {
                        if (string.IsNullOrEmpty(str4) || str4 == "SR" || str4 == "TR" || str4 == "ER" ||
                            str4 == "SI" || str4 == "EI" || str4 == "TI" || str4 == "F" || str4 == "FP")
                        {
                            return "DM";
                        }

                        if (MrkIncidence == null)
                            return str;

                        if (MrkIncidence == "00")
                        {
                            str = "IE";
                            if (str5 != "EL")
                            {
                                if (time <= time2)
                                {
                                    var span = time2 - time;
                                    int num2 = (span.Hours * 60) + span.Minutes;
                                    if (num2 <= 60)
                                    {
                                        str = "EL";
                                        _officialEntry = MrkMarking + " " + inputfix;
                                    }
                                }
                                else if (time <= time3)
                                {
                                    str = "T";
                                    _officialEntry = MrkMarking + " " + MrkTime;
                                    var span2 = time - time2;
                                    double totalSeconds = span2.TotalSeconds;
                                    _tardiness = FormatTime(totalSeconds);
                                }
                                if (string.IsNullOrEmpty(str5))
                                    _rango = dayOfWeek;
                            }
                            return str;
                        }
                        if (MrkIncidence == "01")
                        {
                            str = "IS";
                            if (str5 == "EL" || str5 == "IE" || str5 == "T")
                            {
                                time4 = time2.AddDays(1);
                                if (time < time4)
                                {
                                    str = "SL";
                                    _officialExit = MrkMarking + " " + MrkTime;
                                    if (str != "SL" && _dawn)
                                        _rango = dayOfWeek - 1;
                                }
                            }
                            if (durationDay > 0 && str == "SL" && time < time3)
                            {
                                str = "ST";
                                double totalSeconds = (time3 - time).TotalSeconds;
                                _early = FormatTime(totalSeconds);
                            }
                            return str;
                        }
                        if (MrkIncidence == "02")
                            return "F";
                        if (MrkIncidence == "03")
                            return "D";
                        return str;
                    }

                    // mododato != 2
                    if (MrkIncidence == "00")
                    {
                        str = "IE";
                        if (str5 != "EL")
                        {
                            if (time <= time2)
                            {
                                var span = time2 - time;
                                int num2 = (span.Hours * 60) + span.Minutes;
                                if (num2 <= 60)
                                {
                                    str = "EL";
                                    _officialEntry = MrkMarking + " " + inputfix;
                                }
                            }
                            else if (time <= time3)
                            {
                                str = "T";
                                _officialEntry = MrkMarking + " " + MrkTime;
                                var span2 = time - time2;
                                double totalSeconds = span2.TotalSeconds;
                                _tardiness = FormatTime(totalSeconds);
                            }
                            if (string.IsNullOrEmpty(str5))
                                _rango = dayOfWeek;
                        }
                    }
                    else if (MrkIncidence == "01")
                    {
                        str = "IS";
                        if (str5 == "EL" || str5 == "IE" || str5 == "T")
                        {
                            time4 = time2.AddDays(1);
                            if (time < time4)
                            {
                                str = "SL";
                                _officialExit = MrkMarking + " " + MrkTime;
                                if (str != "SL" && _dawn)
                                    _rango = dayOfWeek - 1;
                            }
                        }
                        if (durationDay > 0 && str == "SL" && time < time3)
                        {
                            str = "ST";
                            double totalSeconds = (time3 - time).TotalSeconds;
                            _early = FormatTime(totalSeconds);
                        }
                    }
                    else if (MrkIncidence == "02")
                    {
                        str = "F";
                    }
                    else if (MrkIncidence == "03")
                    {
                        str = "D";
                    }

                    return str;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        private string MarkingStatusFreeSheduleFd(int WkrID, string MrkMarking, string MrkTime, string MrkIncidence, int? numMark)
        {
            string str = "";

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    string str2 = "";
                    if (numMark.HasValue)
                        str2 = $" AND MrkID = {numMark.Value}";

                    // El día de la semana
                    int dayOfWeek = ((int)DateTime.ParseExact(MrkMarking, "yyyyMMdd", null).DayOfWeek) + 1;

                    string resMa = uow.HumanResourceRepository.HmnMarking_statusMarking(WkrID, numMark);

                    string str4 = resMa ?? "";

                    // Si hay estado previo y no es ninguno de los estados de refrigerio, entrada/salida intermedia o falta
                    if (!string.IsNullOrEmpty(str4) && str4 != "SR" && str4 != "TR" && str4 != "ER" && str4 != "SI" && str4 != "EI" && str4 != "TI")
                    {
                        dayOfWeek = (int)DateTime.ParseExact(MrkMarking, "yyyyMMdd", null).DayOfWeek;
                        if (dayOfWeek == 0) dayOfWeek = 7;

                        _dawn = false;
                        string str5 = LastStateHl(WkrID, MrkMarking, MrkTime, _NumMarking);
                        string str7 = MrkIncidence;

                        if (!string.IsNullOrEmpty(str7))
                        {
                            if (str7 != "00")
                            {
                                if (str7 != "01")
                                {
                                    if (str7 == "02")
                                        return "F";
                                    if (str7 != "03")
                                        return str;
                                    return "D";
                                }
                            }
                            else
                            {
                                str = "IE";
                                if (str5 != "EL")
                                {
                                    str = "EL";
                                    _officialEntry = MrkMarking + " " + MrkTime;
                                    if (string.IsNullOrEmpty(str5))
                                        _rango = dayOfWeek;
                                }
                                return str;
                            }
                            str = "IS";
                            if (str5 != "EL" && str5 != "IE")
                                return str;
                            str = "SL";
                            _officialExit = MrkMarking + " " + MrkTime;
                            if (str != "SL" && _dawn)
                                _rango = dayOfWeek - 1;
                        }
                        return str;
                    }
                    return "DM";
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        private string ProcessLabel018J(string MrkIncidence, string str2, string MrkMarking, string MrkTime)
        {
            string str = "";
            if (!string.IsNullOrEmpty(MrkIncidence))
            {
                if (MrkIncidence != "00")
                {
                    if (MrkIncidence == "01")
                    {
                        str = "IS";
                        if (str2 == "EL" || str2 == "IE")
                        {
                            str = "SL";
                            _officialExit = MrkMarking + " " + MrkTime;
                        }
                        return str;
                    }
                    if (MrkIncidence == "02")
                    {
                        str = "F";
                        if (sSearchVacationByWorker(_rango, MrkMarking) == "VA")
                            str = "VA";
                        if (HmnMarking_searchMissingJustifiedWorker(_rango, MrkMarking, 15) == "FM")
                            str = "FM";
                        if (HmnMarking_searchMissingJustifiedWorker(_rango, MrkMarking, 21) == "FG")
                            str = "FG";
                        if (HmnMarking_searchMissingJustifiedWorker(_rango, MrkMarking, 22) == "FS")
                            str = "FS";
                        if (HmnMarking_searchMissingJustifiedWorker(_rango, MrkMarking, 17) == "FC")
                            str = "FC";
                        if (DayHoliday(MrkMarking) == "Feriado")
                            str = "FE";
                        _rango = (int)DateTime.ParseExact(MrkMarking, "yyyyMMdd", null).DayOfWeek;
                        if (_rango == 0)
                            _rango = 7;
                        return str;
                    }
                    if (MrkIncidence == "03")
                    {
                        return "D";
                    }
                }
                else
                {
                    str = "IE";
                    if (str2 != "EL")
                    {
                        str = "EL";
                        _officialEntry = MrkMarking + " " + MrkTime;
                    }
                }
            }
            return str;
        }
    }
}
