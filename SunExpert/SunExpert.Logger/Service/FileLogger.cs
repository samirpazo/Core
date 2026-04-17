using System;
using System.IO;
using System.Web;
using SunExpert.Logger.Functions;

namespace SunExpert.Logger
{
    public class FileLogger : LogBase
    {
        public string FileName { get; set; }
        public string DirectoryName { get; set; }
        public string FilePath { get; set; }

        public override void Log(Exception ex)
        {



            string Day = DateTime.Now.Day.ToString();
            string Mount = DateTime.Now.Month.ToString();
            string Year = DateTime.Now.Year.ToString();
            string Hour = DateTime.Now.Hour.ToString();
            string Second = DateTime.Now.Second.ToString();
            string Millisecond = DateTime.Now.Millisecond.ToString();

            LogService _logService = new LogService();

            this.DirectoryName = _logService.GetRouteFile().RouteFile + Day + Mount + Year;
            this.FileName = _logService.GetRouteFile().FileName + "_" + Day + Mount + Year + "_" + Hour + Second + Millisecond + ".txt";
            this.FilePath = this.DirectoryName + '/' + this.FileName;



            if (!Directory.Exists(this.DirectoryName))
            {
                Directory.CreateDirectory(this.DirectoryName);

            }

            using (StreamWriter streamWriter = new StreamWriter(this.FilePath))
            {



                Log obj = new Log();

                if (_logService.GetRouteFile().CurrentId != 0)
                    obj.CurrentUserId = base.GetCurrentUserId(HttpContext.Current);

                if (_logService.GetRouteFile().NamePc != 0)
                    obj.NamePc = IPLocal.GetNamePC();

                if (_logService.GetRouteFile().Exception != 0)
                    obj.MsgException = ex;

                if (_logService.GetRouteFile().IPLocal != 0)
                    obj.IPLocal = IPLocal.GetIPLocal();

                if (_logService.GetRouteFile().DateHour != 0)
                    obj.DateHour = DateTime.Now.ToString();

                streamWriter.WriteLine(obj.toString());
                streamWriter.Close();
            }
        }
    }
}
