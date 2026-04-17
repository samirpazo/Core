using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SunExpert.Helper.Service;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        private DateTime _dateDayShift;
        private int _rango;
        private int _NumMarking;
        private string _officialEntry;
        private string _officialExit;
        private string _officialExit2;
        private int _timeRecess;
        private bool _discountPermit;
        private int _mMarkedShift;
        private string _tardiness;
        private DateTime _permit;
        private string _early;
        private bool _dawn;
        private DateTime EPermit;
        private DateTime SPermit;
        private DateTime permit;
        private bool IntervalExists;
        private bool DiscountPermission;
        private string Tardiness;
        
        private string CalculateStatus(int WkrID, string MrkMarking, string MrkTime, string MrkIncidence, byte MrkModeData, int MrkRange)
        {
            string result = string.Empty;
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    string data = string.Empty;
                    DataTable dtShedule = uow.HumanResourceRepository.HmnMarking_ListTimeTabMarking(WkrID, MrkMarking);

                    if (dtShedule.Rows.Count == 0)
                    {
                        data = HmnMarking_SearchVacationByWorker(WkrID, MrkMarking);
                        if (data == "VA")
                        {
                            _dateDayShift = DateTime.ParseExact(MrkMarking, "yyyyMMdd", null);
                            int iDay = (int)_dateDayShift.DayOfWeek;
                            if (iDay == 0)
                                iDay = 7;
                            _rango = iDay;
                        }
                        return data;
                    }

                    DataRow drShedule = dtShedule.Rows[0];
                    bool unlimited = drShedule["SdwUndefined"].ToString() == "True";
                    DateTime dateBeginHour = DateTime.ParseExact(drShedule["BeginDate"].ToString(), "yyyyMMdd", CultureInfo.InvariantCulture);
                    DateTime dateEndHour = DateTime.ParseExact(drShedule["EndDate"].ToString(), "yyyyMMdd", CultureInfo.InvariantCulture);
                    DateTime dateMark = DateTime.ParseExact(MrkMarking, "yyyyMMdd", CultureInfo.InvariantCulture);
                    int codTypeShedule = int.Parse(drShedule["SdsTypeSchedule"].ToString());
                    int codShedule = int.Parse(drShedule["SdsID"].ToString());
                    int codSheduleWorker = int.Parse(drShedule["SdwID"].ToString());

                    // Evaluar como tomar la marcación según el horario
                    if (codTypeShedule == 4) // rotativos
                    {
                        data = MarkingStatus(WkrID, MrkMarking, MrkTime, MrkIncidence, drShedule, codTypeShedule, MrkModeData, codShedule, codSheduleWorker, ref MrkRange);
                    }
                    else if (codTypeShedule == 1)
                    {
                        data = MarkingStatus(WkrID, MrkMarking, MrkTime, MrkIncidence, drShedule, 1, MrkModeData, codShedule, codSheduleWorker, ref MrkRange);
                    }
                    else
                    {
                        if (!unlimited)
                        {
                            // Con límite de fecha - verificar rango
                            if (dateMark.Ticks < dateBeginHour.Ticks || dateMark.Ticks > dateEndHour.Ticks)
                            {
                                data = "";
                                result = data;
                                return result;
                            }
                            else
                            {
                                switch (codTypeShedule)
                                {
                                    case 1:
                                    case 6:
                                        data = MarkingStatus(WkrID, MrkMarking, MrkTime, MrkIncidence, drShedule, 0, MrkModeData, codShedule, codSheduleWorker, ref MrkRange);
                                        break;
                                    case 8:
                                        data = MarkingStatus(WkrID, MrkMarking, MrkTime, MrkIncidence, drShedule, 1, MrkModeData, codShedule, codSheduleWorker, ref MrkRange);
                                        break;
                                    case 2:
                                        data = MarkingStatusFreeShedule(WkrID, MrkMarking, MrkTime, MrkIncidence, codSheduleWorker);
                                        break;
                                    case 3:
                                        if (int.Parse(drShedule["fixedSchedule"].ToString()) != 0 || int.Parse(drShedule["ScheduleRest"].ToString()) != 1)
                                        {
                                            if (int.Parse(drShedule["fixedSchedule"].ToString()) == 1)
                                            {
                                                data = MarkingStatusFreeSheduleFixed(WkrID, MrkMarking, MrkTime, MrkIncidence,
                                                    drShedule["EntryFixed"].ToString(),
                                                    int.Parse(drShedule["DurationDay"].ToString()),
                                                    MrkModeData, _NumMarking);
                                            }
                                        }
                                        else
                                        {
                                            switch (MrkModeData)
                                            {
                                                case 2:
                                                    data = MarkingStatusFreeSheduleFd(WkrID, MrkMarking, MrkTime, MrkIncidence, _NumMarking);
                                                    break;
                                                default:
                                                    data = MarkingStatusFreeShedule(WkrID, MrkMarking, MrkTime, MrkIncidence, 0);
                                                    break;
                                            }
                                        }
                                        break;
                                    case 7:
                                        data = MarkingStatus(WkrID, MrkMarking, MrkTime, MrkIncidence, drShedule, 1, MrkModeData, codShedule, codSheduleWorker, ref MrkRange);
                                        break;
                                    default:
                                        data = MarkingStatusFreeShedule(WkrID, MrkMarking, MrkTime, MrkIncidence, 0);
                                        break;
                                }
                                result = data;
                                return result;
                            }
                        }
                        else
                        {
                            // Sin límite de fecha
                            switch (codTypeShedule)
                            {
                                case 1:
                                case 6:
                                    data = MarkingStatus(WkrID, MrkMarking, MrkTime, MrkIncidence, drShedule, 0, MrkModeData, codShedule, codSheduleWorker, ref MrkRange);
                                    break;
                                case 8:
                                    data = MarkingStatus(WkrID, MrkMarking, MrkTime, MrkIncidence, drShedule, 1, MrkModeData, codShedule, codSheduleWorker, ref MrkRange);
                                    break;
                                case 2:
                                    data = MarkingStatusFreeShedule(WkrID, MrkMarking, MrkTime, MrkIncidence, codSheduleWorker);
                                    break;
                                case 3:
                                    if (int.Parse(drShedule["fixedSchedule"].ToString()) != 0 || int.Parse(drShedule["ScheduleRest"].ToString()) != 1)
                                    {
                                        if (int.Parse(drShedule["fixedSchedule"].ToString()) == 1)
                                        {
                                            data = MarkingStatusFreeSheduleFixed(WkrID, MrkMarking, MrkTime, MrkIncidence,
                                                drShedule["EntryFixed"].ToString(),
                                                int.Parse(drShedule["DurationDay"].ToString()),
                                                MrkModeData, _NumMarking);
                                        }
                                    }
                                    else
                                    {
                                        switch (MrkModeData)
                                        {
                                            case 1:
                                                data = MarkingStatusFreeShedule(WkrID, MrkMarking, MrkTime, MrkIncidence, 0);
                                                break;
                                            case 2:
                                                data = MarkingStatusFreeSheduleFd(WkrID, MrkMarking, MrkTime, MrkIncidence, _NumMarking);
                                                break;
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                    result = data;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return result;
        }

        private string MarkingStatus( int WkrID, string MrkMarking, string MrkTime, string MrkIncidence, DataRow scheduleRow, int TypeShedule, byte MrkType, int scheduleCode, int workerScheduleId, ref int MrkRange)
        {
            string str = string.Empty;
            double totalS = 0;
            bool flag = false;
            string str11 = string.Empty;
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    _mMarkedShift = 0;
                    DataTable tables = null;

                    if (TypeShedule == 0)
                    {
                        tables = HmnMarking_ScheduleOfMarking(WkrID, MrkMarking, MrkTime, MrkIncidence, scheduleCode, MrkType, workerScheduleId, MrkRange);
                    }
                    else if (TypeShedule == 1)
                    {
                        tables = HmnMarking_ScheduleOfMarking(WkrID, MrkMarking, MrkTime, MrkIncidence, scheduleCode, MrkType, workerScheduleId, MrkRange);
                    }
                    else
                    {
                        tables = HmnMarking_ScheduleScheduleTurn(WkrID, MrkMarking, MrkTime, MrkIncidence, scheduleCode, MrkType);
                    }

                    if (MrkIncidence == "00") str = "IE";
                    if (MrkIncidence == "01") str = "IS";
                    if (MrkIncidence == "02") str = "F";

                    if (tables.Rows.Count == 0)
                    {
                        if (uow.HumanResourceRepository.HmnMarking_ScheduleDate(WkrID, MrkMarking).Rows.Count > 0)
                            return str;

                        if (scheduleRow["opHL"].ToString() == "1")
                        {
                            if (MrkIncidence == "02") return "";
                            return HmnMarking_StateHFree(WkrID, MrkMarking, MrkTime, MrkIncidence);
                        }
                        if (scheduleRow["opFDNL"].ToString() == "1")
                        {
                            if (MrkIncidence == "02") return "";
                            return HmnMarking_StateHFree(WkrID, MrkMarking, MrkTime, MrkIncidence);
                        }
                        if (MrkIncidence != "02")
                        {
                            return str;
                        }
                        return "";
                    }

                    DataRow row = tables.Rows[0];
                    int modeTardiness = string.IsNullOrEmpty(row["opT"].ToString()) ? 0 : int.Parse(row["opT"].ToString());
                    bool flag2 = row["Opt7"].ToString() != "0";
                    bool flag3 = row["Opt9"].ToString() != "0";
                    bool flag4 = row["Opt8"].ToString() != "0";
                    int vToleranceE = int.Parse(row["ToleranceIn"].ToString());
                    int num4 = int.Parse(row["ToleranceAbsence"].ToString());
                    int num5 = int.Parse(row["ToleranceBreak"].ToString());
                    DateTime dayTimeMark = DateTime.ParseExact($"{MrkMarking} {MrkTime}", "yyyyMMdd HH:mm:ss", null);
                    DateTime dtOfficialEntry = DateTime.ParseExact(row["TimeIn"].ToString(), "yyyyMMdd HH:mm:ss", null);
                    _officialEntry = dtOfficialEntry.ToString("yyyyMMdd HH:mm:ss");
                    string timeEndRefreshments = row["BreakEndTime"].ToString();
                    string s = row["BreakStartTime"].ToString();
                    _timeRecess = string.IsNullOrEmpty(timeEndRefreshments) ? 0 : int.Parse(row["BreakDuration"].ToString());
                    DateTime dtOfficialEnd = DateTime.ParseExact(row["TimeOut"].ToString(), "yyyyMMdd HH:mm:ss", null);
                    _officialExit = dtOfficialEnd.ToString("yyyyMMdd HH:mm:ss");
                    _officialExit2 = dtOfficialEnd.ToString("hh:mm:ss tt");
                    DateTime iniInterval = dtOfficialEntry.AddMinutes(-vToleranceE); //DateTime.ParseExact(row["IntervalStart"].ToString(), "yyyyMMdd HH:mm:ss", null);
                    DateTime endInterval = dtOfficialEnd.AddMinutes(vToleranceE); //DateTime.ParseExact(row["IntervalEnd"].ToString(), "yyyyMMdd HH:mm:ss", null);

                    // Permisos y vacaciones
                    string str4 = HmnMarking_searchMissingJustifiedWorker(WkrID, MrkMarking, 15);
                    if (string.IsNullOrEmpty(str4)) str4 = HmnMarking_searchMissingJustifiedWorker(WkrID, MrkMarking, 17);
                    if (string.IsNullOrEmpty(str4)) str4 = HmnMarking_searchMissingJustifiedWorker(WkrID, MrkMarking, 21);
                    if (string.IsNullOrEmpty(str4)) str4 = HmnMarking_searchMissingJustifiedWorker(WkrID, MrkMarking, 22);

                    if (string.IsNullOrEmpty(str4))
                    {
                        str4 = HmnMarking_SearchPermissionMarking(
                            WkrID, MrkMarking, dayTimeMark, dtOfficialEntry, dtOfficialEnd,
                            MrkIncidence, vToleranceE);
                    }
                    if (string.IsNullOrEmpty(str4))
                    {
                        str4 = HmnMarking_SearchVacationByWorker(WkrID, MrkMarking);
                    }

                    // Asignación de _discountPermit ya realizada antes
                    switch (str4)
                    {
                        case "FP":
                        case "VA":
                        case "FM":
                        case "FG":
                        case "FS":
                        case "FC":
                            if (MrkIncidence == "02")
                                str = str4;
                            return str;
                        case "PR":
                            _permit = permit;
                            break;
                        case "EP":
                        case "SP":
                        case "TP":
                            flag = true;
                            _permit = permit;
                            if (str4 == "EP" || str4 == "TP")
                                dtOfficialEntry = DateTime.ParseExact($"{MrkMarking} {EPermit:HH:mm:ss}", "yyyyMMdd HH:mm:ss", null);
                            if (str4 == "SP")
                                dtOfficialEnd = DateTime.ParseExact($"{MrkMarking} {EPermit:HH:mm:ss}", "yyyyMMdd HH:mm:ss", null);
                            str = str4;
                            break;
                    }

                    // Intervalo de permit
                    if (IntervalExists)
                    {
                        str4 = HmnMarking_PermitInterval(
                            WkrID, dayTimeMark, MrkIncidence,
                            (row["Opt7"].ToString() == "1") ? vToleranceE : 0,
                            timeEndRefreshments, dtOfficialEntry, dtOfficialEnd,
                            modeTardiness, _NumMarking);

                        switch (str4)
                        {
                            case "SI":
                            case "EI":
                            case "TI":
                                _permit = permit;
                                _tardiness = Tardiness;
                                return str4;
                            case "Ix":
                                return HmnMarking_ReturnStateUndefined(MrkIncidence, dayTimeMark);
                        }
                    }

                    // Lógica de feriado y estados
                    string date = "";
                    if (MrkIncidence == "00")
                        date = MrkMarking;
                    if (MrkIncidence == "01")
                        date = dtOfficialEntry.ToString("yyyyMMdd HH:mm:ss");
                    if (MrkIncidence == "02")
                        date = MrkMarking;

                    string str6 = DayHoliday(date);

                    if (string.IsNullOrEmpty(str6) || (str6 == "Feriado" && scheduleRow["opFDNL"].ToString() == "0"))
                    {
                        switch (MrkIncidence)
                        {
                            case "00":
                                bool flag5 = false;
                                bool flag6 = false;
                                str = "IE";

                                flag6 = uow.HumanResourceRepository.HmnMarking_ExistState(WkrID, iniInterval, endInterval, "", 0, MrkType, _NumMarking, dayTimeMark);

                                //flag6 = HmnMarking_ExistState(WkrID, iniInterval, endInterval, "", 0, MrkType, _NumMarking, dayTimeMark); // Implementa este método
                                if ((iniInterval <= dayTimeMark && dtOfficialEntry >= dayTimeMark) && !flag6)
                                    str = "E";

                                if (string.IsNullOrEmpty(timeEndRefreshments))
                                {
                                    if (dtOfficialEntry <= dayTimeMark && dayTimeMark <= dtOfficialEnd)
                                        flag5 = true;
                                }
                                else
                                {
                                    DateTime time6 = DateTime.ParseExact(timeEndRefreshments, "yyyyMMdd HH:mm:ss", null);
                                    if (dtOfficialEntry <= dayTimeMark && dayTimeMark < time6)
                                        flag5 = true;
                                }
                                if ((str4 == "EP" || str4 == "TP") && flag)
                                    flag5 = true;

                                DateTime time7 = dayTimeMark.AddSeconds(-dayTimeMark.Second);
                                if (flag5)
                                {
                                    DateTime time8;
                                    if (!flag6)
                                        str = "E";
                                    if (flag2)
                                    {
                                        time8 = dtOfficialEntry.AddMinutes(vToleranceE);
                                        if (time7 > time8 && !flag6)
                                        {
                                            str = "T";
                                            TimeSpan span;
                                            if (modeTardiness == 1)
                                            {
                                                span = dayTimeMark - dtOfficialEntry;
                                                totalS = span.TotalSeconds;
                                            }
                                            else
                                            {
                                                span = dayTimeMark - time8;
                                                totalS = span.TotalSeconds;
                                            }
                                            _tardiness = FormatTime(totalS);
                                        }
                                    }
                                    if (flag3)
                                    {
                                        time8 = dtOfficialEntry.AddMinutes(num4);
                                        if (dayTimeMark > time8 && !flag6)
                                        {
                                            if (totalS == 0)
                                            {
                                                totalS = (dayTimeMark - dtOfficialEntry.AddMinutes(num4)).TotalSeconds;
                                            }

                                            string strSQL1 = "";
                                            if (_NumMarking != 0) // Si _NumMarking es int, verifica si es distinto de cero
                                            {
                                                strSQL1 = $" AND MrkID != {_NumMarking}";
                                            }

                                            DataTable table3 = uow.HumanResourceRepository.HmnMarking_statusLastMarking(WkrID, MrkMarking, MrkTime, strSQL1);
                                            if (table3 == null)
                                            {
                                                return "FT";
                                            }

                                            string str7 = (table3.Rows.Count == 0) ? "" : table3.Rows[0]["MrkStatusMarking"].ToString();
                                            if (str7 == "FT")
                                            {
                                                str = "IE";
                                            }
                                            else
                                            {
                                                str = "FT";
                                            }
                                            _tardiness = FormatTime(totalS);
                                        }
                                    }

                                }


                                if (!string.IsNullOrEmpty(timeEndRefreshments))
                                {
                                    DateTime time9 = DateTime.ParseExact(timeEndRefreshments, "yyyyMMdd HH:mm:ss", null);
                                    DateTime time10 = DateTime.ParseExact(s, "yyyyMMdd HH:mm:ss", null);
                                    if (dayTimeMark > time9 && dayTimeMark <= dtOfficialEnd)
                                    {
                                        string strSQL2 = "";
                                        if (_NumMarking != 0)
                                        {
                                            strSQL2 = $" AND MrkID != {_NumMarking}";
                                        }
                                        DataTable table4 = uow.HumanResourceRepository.HmnMarking_statusLastMarking(WkrID, MrkMarking, MrkTime, strSQL2);
                                        if (table4 == null)
                                        {
                                            return "";
                                        }
                                        string str8 = (table4.Rows.Count == 0) ? "" : table4.Rows[0]["MrkStatusMarking"].ToString();
                                        byte? incidents = null;
                                        bool flag7 = uow.HumanResourceRepository.HmnMarking_ExistState(WkrID, time9, time10, "SR", incidents, MrkType, _NumMarking, dayTimeMark);
                                        incidents = null;
                                        bool flag8 = uow.HumanResourceRepository.HmnMarking_ExistState(WkrID, time9, time10, "ER", incidents, MrkType, _NumMarking, dayTimeMark);
                                        bool flag9 = uow.HumanResourceRepository.HmnMarking_ExistState(WkrID, time9, time10, "TR", null, MrkType, _NumMarking, dayTimeMark);
                                        if ((flag7 && !flag8 && !flag9) && str8 == "SR")
                                        {
                                            DateTime time11 = Convert.ToDateTime(table4.Rows[0]["MrkMarking"]);
                                            str = "ER";
                                            double num6 = (row["Opt9"].ToString() == "1") ? Convert.ToDouble(int.Parse(row["ToleranceBreak"].ToString())) : 0;
                                            int num7 = int.Parse(row["BreakDuration"].ToString());

                                            if (Util.DifFec("n", time9, dayTimeMark) >= 0 && Util.DifFec("n", time9, dayTimeMark.AddMinutes(num6)) <= 0)
                                            {
                                                if (Util.DifFec("n", time11.AddMinutes(num6 + num7), dayTimeMark) > 0)
                                                {
                                                    num5 = (modeTardiness == 1) ? 0 : (int)num6;
                                                    totalS = Util.DifFec("s", time11.AddMinutes(num5 + num7), dayTimeMark);
                                                    _tardiness = FormatTime(totalS);
                                                    str = "TR";
                                                }
                                            }
                                            else
                                            {
                                                num5 = (modeTardiness == 1) ? 0 : (int)num6;
                                                totalS = Util.DifFec("s", time11.AddMinutes(num5 + num7), dayTimeMark);
                                                //if (totalS > 0)
                                                //{
                                                //    if (!_discountPermit && str4 == "PR")
                                                //    {
                                                //        string str9 = $"{MrkMarking} {_permit:HH:mm:ss}";
                                                //        totalS = totalS - Util.DifFec("s", 3, time11.AddMinutes(num5 + num7), str9);

                                                //    }
                                                //    _tardiness = FormatTime(totalS);
                                                //    str = "TR";
                                                //}
                                            }
                                        }
                                    }
                                }
                                if (flag && ((str4 == "EP" || str4 == "TP") && (str != "FT" && str != "TR" && str != "ER")))
                                {
                                    string strSQL3 = "";
                                    if (_NumMarking != 0)
                                    {
                                        strSQL3 = $" AND MrkID != {_NumMarking}";
                                    }
                                    DataTable table5 = uow.HumanResourceRepository.HmnMarking_statusLastMarking(WkrID, MrkMarking, MrkTime, strSQL3);
                                    if (table5 == null)
                                    {
                                        return str4;
                                    }
                                    string str10 = (table5.Rows.Count == 0) ? "" : table5.Rows[0]["MrkStatusMarking"].ToString();
                                    if (str10 == str4)
                                    {
                                        str = "IE";
                                    }
                                    else if (str4 == "TP" && str10 == "EP")
                                    {
                                        str = "IE";
                                    }
                                    else
                                    {
                                        str = str4;
                                    }
                                }
                                break;
                            case "01":
                                // Lógica de salida
                                bool flag10 = false;
                                str = "IS";
                                bool flag11 = uow.HumanResourceRepository.HmnMarking_ExistState(WkrID, iniInterval, endInterval, "", 1, MrkType, _NumMarking, dayTimeMark);
                                DateTime time12 = dayTimeMark;
                                DateTime time13 = endInterval; //DateTime.ParseExact(row["IntervalEnd"].ToString(), "yyyyMMdd HH:mm:ss", null);
                                //06:36:00      06:40:00         11:57:00
                                //if ((dtOfficialEnd <= time12 && time12 <= time13) && !flag11) // original => salida a partir del h. salida tomando 15 min de tolerancia
                                if ((dtOfficialEntry <= time12 && time12 <= time13) && !flag11)
                                {
                                    str = "S";
                                }
                                bool flag12 = uow.HumanResourceRepository.HmnMarking_ExistState(WkrID, iniInterval, endInterval, "", 0, MrkType, _NumMarking, dayTimeMark);
                                if (string.IsNullOrEmpty(timeEndRefreshments))
                                {
                                    if (dtOfficialEntry <= time12 && time12 < dtOfficialEnd)
                                    {
                                        flag10 = true;
                                    }
                                }
                                else if (DateTime.ParseExact(s, "yyyyMMdd HH:mm:ss", null) < time12 && time12 < dtOfficialEnd)
                                {
                                    flag10 = true;
                                }
                                if (flag10 && !flag11 && str != "S") // se añadio => && str != "S"
                                {
                                    str = "ST";
                                    totalS = Util.DifFec("s", time12, dtOfficialEnd);
                                    _early = FormatTime(totalS);
                                }
                                if (!string.IsNullOrEmpty(timeEndRefreshments) &&
                                    !((Util.DifFec("n", 3, row["BreakEndTime"].ToString(), time12) < 0 ||
                                       Util.DifFec("n", 3, row["BreakStartTime"].ToString(), time12) >= 0) ||
                                       uow.HumanResourceRepository.HmnMarking_ExistState(WkrID, iniInterval, endInterval, "SR", null, MrkType, _NumMarking, dayTimeMark)))
                                {
                                    str = "SR";
                                }
                                if (flag)
                                {
                                    switch (str)
                                    {
                                        case "S":
                                        case "ST":
                                        case "SR":
                                            str = "SP";
                                            break;
                                    }
                                }
                                break;
                            case "02":
                                if (str6 == "Feriado" && MrkIncidence == "02")
                                    str = "FE";
                                else
                                    str = "F";
                                break;
                        }
                        str11 = str;
                    }
                    else if (MrkIncidence == "02")
                    {
                        return (str6 == "Feriado") ? "FE" : "NL";
                    }
                    if (scheduleRow["opFDNL"].ToString() == "1")
                    {
                        str = HmnMarking_StateHFree(WkrID, MrkMarking, MrkTime, MrkIncidence);
                    }

                    str11 = str;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return str11;
        }
        
        private string HmnMarking_StateHFree(int WkrID, string MrkMarking, string MrkTime, string MrkIncidence)
        {
            string str = "";
            int dayOfWeek = (int)DateTime.ParseExact(MrkMarking, "yyyyMMdd", null).DayOfWeek;
            if (dayOfWeek == 0)
                dayOfWeek = 7;

            _dawn = false;
            string str2 = LastStateHl(WkrID, MrkMarking, MrkTime, _NumMarking);
            string str4 = MrkIncidence;

            if (!string.IsNullOrEmpty(str4))
            {
                if (str4 != "00")
                {
                    if (str4 != "01")
                    {
                        if (str4 != "02")
                            return str;
                        return "F";
                    }
                }
                else
                {
                    str = "IE";
                    if (str2 != "EL")
                    {
                        str = "EL";
                        _officialEntry = MrkMarking + " " + MrkTime;
                        _dateDayShift = DateTime.ParseExact(MrkMarking + " " + MrkTime, "yyyyMMdd HH:mm:ss", null);
                        _rango = dayOfWeek;
                    }
                    return str;
                }
                str = "IS";
                if (str2 != "EL" && str2 != "IE")
                    return str;
                str = "SL";
                _officialExit = MrkMarking + " " + MrkTime;
                if (str == "SL")
                    return str;
                if (_dawn)
                    _rango = dayOfWeek - 1;
            }
            return str;
        }
        
        private string HmnMarking_ReturnStateUndefined(string Incidence, DateTime MrkMarkingDate)
        {
            _tardiness = string.Empty;
            _officialEntry = string.Empty;
            _timeRecess = 0;
            _officialExit = string.Empty;
            _permit = DateTime.MinValue;
            _dawn = false;
            _early = string.Empty;
            _officialExit2 = string.Empty;
            _mMarkedShift = 0;

            int dayOfWeek = (int)MrkMarkingDate.DayOfWeek;
            if (dayOfWeek == 0)
                dayOfWeek = 7;
            _rango = dayOfWeek;
            _discountPermit = false;
            _dateDayShift = MrkMarkingDate;

            string str = string.Empty;
            string str3 = Incidence;
            if (str3 == null)
                return str;

            if (str3 != "00")
            {
                if (str3 != "01")
                {
                    if (str3 != "02")
                        return str;
                    return "IF";
                }
            }
            else
            {
                return "IE";
            }
            return "IS";
        }

        private string LastStateHl(int WkrID, string Date, string Time, int? numMarc)
        {
            string str8 = string.Empty;
            try
            {
                string str = "";
                string str2 = "";
                string str3 = "";
                string s = "";
                string str5 = "";
                string str6 = numMarc.HasValue ? $" AND MrkID != {numMarc.Value}" : "";
                DataRow row;
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    row = uow.HumanResourceRepository.HmnMarking_statusHL(WkrID, Date, Time, str6);
                }
                
                _dawn = false;

                if (row != null)
                {
                    str = row["MrkStatusMarking"].ToString();
                    str2 = row["Range"].ToString();
                    str3 = row["MrkDate"].ToString();
                    s = row["Shift"].ToString();
                    str5 = row["DateDayMark"].ToString();

                    if (str == "EL")
                    {
                        if (Util.DifFec("d", 1, str3, Date) == 1)
                        {
                            _dawn = true;
                            _dateDayShift = DateTime.ParseExact(str3, "yyyyMMdd HH:mm:ss", null);
                        }
                        else
                        {
                            _dawn = false;
                            _dateDayShift = DateTime.ParseExact(Date, "yyyyMMdd", null);
                        }
                        _mMarkedShift = int.Parse(s);
                    }

                    switch (str)
                    {
                        case "SL":
                        case "S":
                        case "ST":
                        case "IF":
                            _dateDayShift = DateTime.ParseExact(Date, "yyyyMMdd", null);
                            if (str5 == _dateDayShift.ToString("yyyyMMdd"))
                            {
                                if (Util.DifFec("h", 3, str3, $"{Date} {Time}") < 8)
                                {
                                    _mMarkedShift = int.Parse(s) + 1;
                                }
                                // else: no cambia _mMarkedShift
                            }
                            break;
                    }
                }
                else
                {
                    _dateDayShift = DateTime.ParseExact(Date, "yyyyMMdd", null);
                }

                // Ajuste para varios estados
                if (str == "IS" || str == "IE" || str == "F" || str == "FE" || str == "VA" || str == "FM" || str == "FG" || str == "FS" || str == "FC")
                {
                    _dateDayShift = DateTime.ParseExact(Date, "yyyyMMdd", null);
                }

                // Día de la semana
                if (row != null)
                {
                    _rango = (int)_dateDayShift.DayOfWeek;
                }

                // CAMBIO PARA HORA LIBRE
                if (str == "SL")
                {
                    if (Util.DifFec("h", 3, str3, $"{Date} {Time}") < 8)
                    {
                        _rango = int.Parse(str2);
                    }
                }
                if (str == "EL" && s == "1")
                {
                    _rango = int.Parse(str2);
                }
                // FIN CAMBIO HORA LIBRE

                if (_rango == 0)
                    _rango = 7;

                str8 = str;
            }
            catch (Exception ex)
            {
                throw ex.GetBaseException();
            }
            return str8;
        }

    }
}
