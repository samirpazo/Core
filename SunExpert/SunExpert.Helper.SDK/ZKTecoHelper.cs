using System;
using System.Collections.Generic;
using System.Linq;
using zkemkeeper;

namespace SunExpert.Helper.SDK
{
    public static class ZKTecoHelper
    {
        private static string timeFormat = "yyyy-MM-dd HH:mm:ss";

        #region Conectivity
        public static void EnabledToRealEventDev(CZKEM device)
        {
            if (!device.RegEvent(0, 1))
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0)
                    throw new Exception("*No se pudo habilitar para eventos, ErrorCode=" + errorCode.ToString());
            }
        }
        /// <summary>
        /// Conectar mediante TCP
        /// </summary>
        /// <returns>Conectado o Devuelve excepcion</returns>
        public static bool ConnectTCPDev(string ip, int port, int commKey, CZKEM device)
        {
            if (ip == "" || port == 0)
                throw new Exception("IP o Puerto vacio");

            if (port <= 0 || port > 65535)
                throw new Exception("Puerto incorrecto");

            if (commKey < 0 || commKey > 999999)
                throw new Exception("*CommKey incorrecto");

            bool isConnected = false;

            device.SetCommPassword(commKey);

            if (device.Connect_Net(ip, port))
            {
                isConnected = true;
            }
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0 && errorCode != -307)
                    throw new Exception("*No se pudo conectar equipo " + ip + ", ErrorCode=" + errorCode.ToString());
            }
            return isConnected;
        }
        public static bool CancelOperationDev(CZKEM device)
        {
            bool isValid = false;

            if (device.CancelOperation())
            {
                isValid = true;
            }
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);
                if (errorCode != 0)
                    throw new Exception("*No se pudo cancelar operación, ErrorCode = " + errorCode.ToString());
            }

            return isValid;
        }
        #endregion

        #region Time
        /// <summary>
        /// Modifica la hora del dispositivo segun maquina donde se ejecuta este servicio
        /// </summary>
        /// <param name="device"></param>
        public static void SetDeviceTimeDev(CZKEM device)
        {
            device.SetDeviceTime(0);
        }
        /// <summary>
        /// Obtener registro de marcaciones del dispositivo
        /// </summary>
        public static List<AttendanceCE> GetDeviceTimeLogDev(DateTime fromTime, DateTime toTime, CZKEM device)
        {
            List<AttendanceCE> atts = new List<AttendanceCE>();

            if (device.ReadTimeGLogData(0, fromTime.ToString(timeFormat), toTime.ToString(timeFormat)))
                atts = GetReadTimeLogDev(device);
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0)
                    throw new Exception("*No se pudo obtener log por periodo, ErrorCode=" + errorCode.ToString());
            }

            return atts;

        }
        public static List<AttendanceCE> GetDeviceTimeLogDev(CZKEM device)
        {
            List<AttendanceCE> atts = new List<AttendanceCE>();

            if (device.ReadGeneralLogData(0))
                atts = GetReadTimeLogDev(device);
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0)
                    throw new Exception("*No se pudo obtener log total, ErrorCode=" + errorCode.ToString());
            }

            return atts;
        }
        private static List<AttendanceCE> GetReadTimeLogDev(CZKEM device)
        {
            List<AttendanceCE> atts = new List<AttendanceCE>();

            string sdwEnrollNumber = "";
            int idwVerifyMode = 0;
            int idwInOutMode = 0;
            int idwYear = 0;
            int idwMonth = 0;
            int idwDay = 0;
            int idwHour = 0;
            int idwMinute = 0;
            int idwSecond = 0;
            int idwWorkcode = 0;

            while (device.SSR_GetGeneralLogData(0, out sdwEnrollNumber, out idwVerifyMode,
                        out idwInOutMode, out idwYear, out idwMonth, out idwDay, out idwHour, out idwMinute, out idwSecond, ref idwWorkcode))//get records from the memory
            {
                atts.Add(new AttendanceCE()
                {
                    WkrID = int.Parse(sdwEnrollNumber),
                    AttTime = DateTime.Parse(idwYear + "-" + idwMonth + "-" + idwDay + " " + idwHour + ":" + idwMinute + ":" + idwSecond),
                    TypeAttendance = byte.Parse(idwInOutMode.ToString())
                });
            }

            return atts;
        }
        public static void ClearDeviceTimeLogDev(DateTime fromTime, DateTime toTime, CZKEM device)
        {
            if (device.DeleteAttlogBetweenTheDate(0, fromTime.ToString(timeFormat), toTime.ToString(timeFormat)))
                device.RefreshData(0);
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0)
                    throw new Exception("*No se pudo obtener log por periodo, ErrorCode=" + errorCode.ToString());
            }
        }
        public static void ClearDeviceTimeLogDev(DateTime toTime, CZKEM device)
        {
            if (device.DeleteAttlogByTime(0, toTime.ToString(timeFormat)))
                device.RefreshData(0);
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0)
                    throw new Exception("*No se pudo obtener log por periodo, ErrorCode=" + errorCode.ToString());
            }
        }
        public static void ClearDeviceTimeLogDev(CZKEM device)
        {
            if (device.ClearGLog(0))
                device.RefreshData(0);
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0)
                    throw new Exception("*No se pudo obtener log por periodo, ErrorCode=" + errorCode.ToString());
            }
        }
        #endregion

        #region User
        public static WorkerCE GetWorkerDev(CZKEM device, int wkrID, bool inFingerprint)
        {
            bool bEnabled = false;
            string sName = "";
            string sPassword = "";
            string sFPTmpData = "";
            int iPrivilege = 0;
            int idwFingerIndex = 0;
            int iFPTmpLength = 0;

            WorkerCE wkr = new WorkerCE();

            #region CreateWorker

            if (device.SSR_GetUserInfo(0, wkrID.ToString(), out sName, out sPassword, out iPrivilege, out bEnabled))
            {
                wkr.WkrID = wkrID;
                wkr.WkrName = sName;
                wkr.SecStatus = (byte)(bEnabled ? 1 : 0);

                #endregion

                if (inFingerprint)
                {
                    wkr.Fingerprints = new List<FingerprintCE>();
                    #region CreateFingerprint

                    for (idwFingerIndex = 0; idwFingerIndex < 10; idwFingerIndex++)
                    {
                        if (device.SSR_GetUserTmpStr(0, wkrID.ToString(), idwFingerIndex, out sFPTmpData, out iFPTmpLength))//get the corresponding templates string and length from the memory
                        {
                            FingerprintCE fgp = new FingerprintCE();
                            fgp.TypeFinger = (byte)idwFingerIndex;
                            fgp.NfpValue = sFPTmpData;
                            fgp.WkrID = int.Parse(wkrID.ToString());

                            wkr.Fingerprints.Add(fgp);
                        }
                    }

                    #endregion
                }
            }
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0)
                    throw new Exception("*No se pudo borrar usuario, ErrorCode=" + errorCode.ToString());
            }
            return wkr;
        }
        public static List<WorkerCE> GetWorkerDev(CZKEM device, bool inFingerprint)
        {
            string wkrID = "";
            bool bEnabled = false;
            string sName = "";
            string sPassword = "";
            string sFPTmpData = "";
            int iPrivilege = 0;
            int idwFingerIndex = 0;
            int iFlag = 0;
            int iFPTmpLength = 0;

            List<WorkerCE> list = new List<WorkerCE>();

            // device.EnableDevice(0, false);
            device.ReadAllUserID(0);//read all the user information to the memory
            if (inFingerprint)
                device.ReadAllTemplate(0);//read all the users' fingerprint templates to the memory

            while (device.SSR_GetAllUserInfo(0, out wkrID, out sName, out sPassword, out iPrivilege, out bEnabled))//get all the users' information from the memory
            {
                WorkerCE wkr = new WorkerCE();

                #region CreateWorker

                wkr.WkrID = int.Parse(wkrID);
                wkr.WkrName = sName;
                wkr.SecStatus = (byte)(bEnabled ? 1 : 0);

                #endregion

                if (inFingerprint)
                {
                    wkr.Fingerprints = new List<FingerprintCE>();

                    #region CreateFingerprint

                    for (idwFingerIndex = 0; idwFingerIndex < 10; idwFingerIndex++)
                    {
                        if (device.GetUserTmpExStr(0, wkrID, idwFingerIndex, out iFlag, out sFPTmpData, out iFPTmpLength))//get the corresponding templates string and length from the memory
                        {
                            FingerprintCE fgp = new FingerprintCE();
                            fgp.TypeFinger = (byte)idwFingerIndex;
                            fgp.NfpValue = sFPTmpData;
                            fgp.WkrID = int.Parse(wkrID);

                            wkr.Fingerprints.Add(fgp);
                        }
                    }

                    #endregion
                }
                list.Add(wkr);
            }

            //  device.EnableDevice(0, true);
            return list;
        }
        public static void SetWorkerDev(CZKEM device, List<WorkerCE> workers)
        {
            device.EnableDevice(0, false);
            if (device.BeginBatchUpdate(0, 1))//create memory space for batching data
            {
                // workers.Where(wkr => wkr.Fingerprints.Count > 0).All(wkr =>
                workers.All(wkr =>
                {
                    device.SSR_SetUserInfo(0, wkr.WkrID.ToString(), wkr.WkrName, "", 0, true);
                    device.SSR_DeleteEnrollData(0, wkr.WkrID.ToString(), 11);
                    wkr.Fingerprints.All(fgp =>
                    {
                        device.SetUserTmpExStr(0, wkr.WkrID.ToString(), fgp.TypeFinger, 1, fgp.NfpValue);//upload templates information to the device
                        return true;
                    });
                    return true;
                });
            }
            device.BatchUpdate(0);
            device.RefreshData(0);
            device.EnableDevice(0, true);
        }
        public static void SetWorkerDev(CZKEM device, WorkerCE worker)
        {
            device.EnableDevice(0, false);
            device.SetUserInfo(0, worker.WkrID, worker.WkrName, worker.Password, worker.Privilege, true);
            device.BatchUpdate(0);
            device.RefreshData(0);
            device.EnableDevice(0, true);
        }
        public static bool OnlineEnrollDev(CZKEM device, int wkrID, int fingerIndex)
        {
            bool isValid = false;
            ///FingerIndex: Numero de dedo(0-9)

            device.CancelOperation();
            //If the specified index of user's templates has existed ,delete it first
            device.SSR_DelUserTmpExt(0, wkrID.ToString(), fingerIndex);
            if (device.StartEnrollEx(wkrID.ToString(), fingerIndex, 1))
            {
                isValid = device.StartIdentify();
                //After enrolling templates,you should let the device into the 1:N verification condition
            }
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);
                if (errorCode != 0)
                    throw new Exception("*No se pudo conectar enrollar, ErrorCode = " + errorCode.ToString());
            }

            return isValid;
        }
        public static bool ClearWorkerDev(CZKEM device, int wkrID)
        {

            bool delete = false;
            /*
             bakcupnumber:
             0-9:Fingerprint index,delete the specified fingerprint template.
                 If there is no any other fingerprints and password is empty,
                 then delete the user.
             10:Clear password. If there is no fingerprint, delete the user.
             11:Clear the user's all fingerprint templates.
             12:Delete the user.
             */
            if (device.SSR_DeleteEnrollData(0, wkrID.ToString(), 12)) //
            {
                device.RefreshData(0);//the data in the device should be refreshed
                delete = true;
            }
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0)
                    throw new Exception("*No se pudo borrar usuario, ErrorCode=" + errorCode.ToString());
            }

            return delete;
        }
        public static bool ClearWorkerFingersprintDev(CZKEM device, int wkrID)
        {
            bool delete = false;
            /*
             bakcupnumber:
             0-9:Fingerprint index,delete the specified fingerprint template.
                 If there is no any other fingerprints and password is empty,
                 then delete the user.
             10:Clear password. If there is no fingerprint, delete the user.
             11:Clear the user's all fingerprint templates.
             12:Delete the user.
             */

            if (device.SSR_DeleteEnrollData(0, wkrID.ToString(), 11))
            {
                device.RefreshData(0);//the data in the device should be refreshed
                delete = true;
            }
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);

                if (errorCode != 0)
                    throw new Exception("*No se pudo borrar huellas de usuario, ErrorCode=" + errorCode.ToString());
            }

            return delete;
        }

        #endregion

        #region Device
        public static bool WriteLCDDev(CZKEM device, string message)
        {
            bool isWrite = false;

            if (device.WriteLCD(0, 0, message))
            {
                isWrite = true;
            }
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);
                if (errorCode != 0)
                    throw new Exception("*No se pudo limpiar equipo, ErrorCode = " + errorCode.ToString());

            }
            return isWrite;
        }
        public static bool ClearAllDataDev(CZKEM device)
        {
            bool isClear = false;
            if (device.ClearKeeperData(0))
            {
                device.RefreshData(0);//the data in the device should be refreshed
                isClear = true;
            }
            else
            {
                int errorCode = 0;
                device.GetLastError(ref errorCode);
                if (errorCode != 0)
                    throw new Exception("*No se pudo limpiar equipo, ErrorCode = " + errorCode.ToString());

            }
            return isClear;
        }
        #endregion

        #region Events

        public static void OnDisconnectedDeviceDev()
        {
            Console.WriteLine("Desconectado");
        }
        public static void OnConnectedDeviceDev()
        {
            Console.WriteLine("Conectado");
        }
        public static void OnDoor(int EventType)
        {
            Console.WriteLine("Door opened" + "...EventType=" + EventType.ToString());
        }
        //Si pasa la verificación
        public static void OnAttTransactionEx(string EnrollNumber, int IsInValid, int AttState, int VerifyMethod, int Year, int Month, int Day, int Hour, int Minute, int Second, int WorkCode)
        {
            string time = Year + "-" + Month + "-" + Day + " " + Hour + ":" + Minute + ":" + Second;
            Console.WriteLine("Verify OK.UserID=" + EnrollNumber + " isInvalid=" + IsInValid.ToString() + " state=" + AttState.ToString() + " verifystyle=" + VerifyMethod.ToString() + " time=" + time);
        }
        #endregion
    }

    public enum TypeAttendance : byte
    {
        Entrada = 0,
        Salida = 1,
        SalidaDescanso = 2,
        EntradaDescanso = 3,
        EntradaTE = 4,
        SalidaTE = 5
    }
    public class AttendanceCE
    {
        public int WkrID { get; set; }
        public DateTime AttTime { get; set; }
        public byte TypeAttendance { get; set; }
        public byte SecStatus { get; set; }
        public AttendanceCE() { }

    }
    public class WorkerCE
    {
        public WorkerCE() { }
        public int WkrID { get; set; }
        public string WkrName { get; set; }
        public byte SecStatus { get; set; }
        public int Privilege { get; set; }
        public string Cardnumber { get; set; }
        public string Password { get; set; }
        public List<FingerprintCE> Fingerprints { get; set; }
    }
    public class FingerprintCE
    {
        public FingerprintCE() { }
        public int WkrID { get; set; }
        public byte TypeFinger { get; set; }
        /// <summary>
        /// BASE64
        /// </summary>
        public string NfpValue { get; set; }
    }
}
