using System;

namespace SunExpert.Logger
{
    public class Log
    {
        public Exception MsgException { get; set; }
        public int CurrentUserId { get; set; }
        public string DateHour { get; set; }
        public string NamePc { get; set; }
        public string IPLocal { get; set; }

        public string toString()
        {
            string result;
            result = "Fecha/Hora: " + DateHour + ", User: " + CurrentUserId + ", Name Pc: " + NamePc + ", IP Local: " + IPLocal + ", Excepcion: " + MsgException;
            return result;
        }
    }
}
