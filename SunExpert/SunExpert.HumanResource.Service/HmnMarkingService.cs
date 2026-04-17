using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices.ComTypes;
using SunExpert.Helper.Plugin;
using SunExpert.HumanResource.Domain;
using SunExpert.HumanResource.Domain.Customize;
using SunExpert.HumanResource.Domain.Entity;
using SunExpert.HumanResource.Domain.Filter;
using SunExpert.HumanResource.RepositoryInterface;
using SunExpert.Logger;

namespace SunExpert.HumanResource.Service
{
    public partial class HumanResourceService
    {
        private int UsrUpdateID = 0;
        public DataTableAdapter HmnMarking_P(DataTableRequest dtr)
        {
            try
            {
                using (IHumanResourceUoW uow = GetUoWInstance())
                {
                    var answer = uow.HumanResourceRepository.HmnMarking_P(dtr);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex;
            }
        }

        public HmnMarking HmnMarking_S(HmnMarking obj)
        {

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    //if (string.IsNullOrEmpty(obj.MrkObservation))
                    //{
                    //    obj.MrkObservation = "marcacion-manual";
                    //}
                    //_NumMarking = obj.MrkID;
                    //obj.BieID = 1;

                    //byte mode = (byte)(obj.MrkID != 0 ? 2 : 1);

                    //string status = CalculateStatus(
                    //    Convert.ToInt32(obj.WkrID),
                    //    obj.MrkMarking?.ToString("yyyyMMdd") ?? "",
                    //    obj.MrkMarking?.ToString("HH:mm:ss") ?? "",
                    //    obj.MrkIncidence?.ToString() ?? "",
                    //    mode,
                    //    0);

                    //obj.MrkStatusMarking = status;

                    if (obj.MrkID != 0)
                    {
                        obj.MrkStatusMarking = "";
                        uow.HumanResourceRepository.Attach<HmnMarking>(obj);
                    }
                    else
                    {
                        uow.HumanResourceRepository.Add<HmnMarking>(obj);
                    }

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }

                return obj;
            }
        }

        #region Marking  - Duplicate
        public HmnMarking HmnMarking_Duplicate(HmnMarking obj)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.MrkID != 0)
                    {
                        uow.HumanResourceRepository.HmnMarking_Duplicate(obj);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return obj;
        }
        #endregion
        #region Marking  - Insert From Biometric
        public bool HmnMarking_insertMarkingFromBiometric(int workerID, DateTime date, string ipAddress)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    bool rpta = uow.HumanResourceRepository.HmnMarking_insertMarkingFromBiometric(workerID, date, ipAddress);
                    return rpta;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion
        public List<HmnMarkingCE> HmnMarking_VerificationMarking(HmnMarkingFilter obj)
        {
            List<HmnMarkingCE> data = new List<HmnMarkingCE>();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {

                try
                {
                    if (obj.WkrID != 0)
                    {
                        data = uow.HumanResourceRepository.HmnMarking_VerificationMarking(obj);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return data;
        }
        public DataTable HmnMarking_CalculateStatus(HmnMarkingFilter filter)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    DataTable dta = uow.HumanResourceRepository.HmnMarking_DialingQuery(filter);
                    UsrUpdateID = filter.UsrUpdateID ?? 0;
                    foreach (DataRow row in dta.Rows)
                    {
                        // Conversión explícita de tipos desde DataRow
                        short num = HmnMarking_EditMarkState(
                            row["MrkID"],           // idmarcacion
                            row["MrkMarking"],   // Fecha
                            row["MrkTime"],      // Hora (o TimeSpan si solo es hora)
                            row["WkrID"],           // fktrabajador
                            row["MrkIncidence"],   // incidencia
                            row["MrkType"],        // tipo
                            row["MrkObservation"], // observacion
                            row["BieID"],           // fkequipo
                            row["MrkRange"]          // rango
                        );

                    }

                    return dta;
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        public short HmnMarking_EditMarkState(object MrkID, object MrkMarking, object MrkTime, object WkrID, object MrkIncidence, object MrkType, object MrkObservation, object BieID, object MrkRange)
        {
            short result = 0;

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    _NumMarking = Convert.ToInt32(MrkID);
                    string fecha = MrkMarking.ToString();
                    string hora = MrkTime.ToString();

                    var dateTime = DateTime.ParseExact($"{fecha} {hora}", "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture);

                    string status = CalculateStatus(
                        Convert.ToInt32(WkrID),
                        MrkMarking.ToString(),
                        MrkTime.ToString(),
                        MrkIncidence.ToString(),
                        2,
                        Convert.ToInt32(MrkRange));

                    if (string.IsNullOrEmpty(status))
                    {
                        switch (MrkIncidence.ToString())
                        {
                            case "00": status = "IE"; break;
                            case "01": status = "IS"; break;
                            case "02": status = "IF"; break;
                        }
                    }

                    var marking = new HmnMarkingCE
                    {
                        MrkID = _NumMarking,

                        // Verificar DBNull antes de convertir - para object types
                        BieID = Convert.IsDBNull(BieID) ? 0 : Convert.ToInt32(BieID),

                        MrkMarking = dateTime,

                        // Verificar DBNull antes de convertir - para object types
                        WkrID = Convert.IsDBNull(WkrID) ? 0 : Convert.ToInt32(WkrID),

                        // Verificar DBNull para string - para object types
                        MrkIncidence = Convert.IsDBNull(MrkIncidence) ? "" : MrkIncidence.ToString(),

                        // Verificar DBNull antes de convertir a byte - para object types
                        MrkType = Convert.IsDBNull(MrkType) ? (byte)0 : Convert.ToByte(MrkType),

                        MrkStatusMarking = status,

                        // Verificar DBNull para observaciones - para object types
                        MrkObservation = Convert.IsDBNull(MrkObservation) || MrkObservation == null ? "" : MrkObservation.ToString(),

                        UsrID = 1,

                        // Verificar DBNull para fechas oficiales - para strings o objects
                        MrkOfficialEntry = Convert.IsDBNull(_officialEntry) || string.IsNullOrEmpty(_officialEntry?.ToString())
                        ? dateTime
                        : DateTime.ParseExact(_officialEntry.ToString(), "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture),

                        MrkOfficialExit = Convert.IsDBNull(_officialExit) || string.IsNullOrEmpty(_officialExit?.ToString())
                        ? dateTime
                        : DateTime.ParseExact(_officialExit.ToString(), "yyyyMMdd HH:mm:ss", CultureInfo.InvariantCulture),

                        // Para *timeRecess - ajustar según el tipo
                        MrkOfficialRefreshment = _timeRecess, // Si ya es TimeSpan y no puede ser DBNull
                                                              // Si puede ser DBNull: Convert.IsDBNull(*timeRecess) ? TimeSpan.Zero : (TimeSpan)*timeRecess,

                        // Verificar DBNull para valores booleanos - para object types
                        MrkDawn = Convert.IsDBNull(_dawn) ? (byte)0 : (byte)(Convert.ToBoolean(_dawn) ? 1 : 0),

                        // Verificar DBNull para shift - para object types
                        MrkShift = Convert.IsDBNull(_mMarkedShift) ? (byte)0 : Convert.ToByte(_mMarkedShift),

                        // Verificar DBNull para rango - para object types
                        MrkRange = Convert.IsDBNull(_rango) ? 0 : Convert.ToInt32(_rango),

                        // Para strings que pueden ser DBNull o null
                        MrkEarly = string.IsNullOrEmpty(_early)
                        ? (TimeSpan?)null
                        : TimeSpan.Parse(_early),

                        // Para strings que pueden ser DBNull o null
                        MrkTardiness = string.IsNullOrEmpty(_tardiness)
                        ? (TimeSpan?)null
                        : TimeSpan.Parse(_tardiness),

                        MrkStatus = 1,

                        // Verificar DBNull para UsrUpdateID - para object types
                        UsrUpdateID = Convert.IsDBNull(UsrUpdateID) ? 0 : Convert.ToInt32(UsrUpdateID),
                    };


                    HmnMarkingCE dt = uow.HumanResourceRepository.HmnMarking_Update(marking);

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            
            }

            return result;
        }

        public List<HmnMarkingCE> HmnMarking_GetMarkingByWorkerAndDate(int WkrID, DateTime StarTime, DateTime EndDate)
        {
            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.HumanResourceRepository.HmnMarking_GetMarkingByWorkerAndDate(WkrID, StarTime, EndDate);
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public HmnMarkingCE HmnMarking_I(HmnMarkingInsertCE obj)
        {
            HmnMarkingCE dta = new HmnMarkingCE();

            using (IHumanResourceUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.WkrID != 0)
                    {
                        dta = uow.HumanResourceRepository.HmnMarking_I(obj);
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
            return dta;
        }
    }
}
