using System;

namespace SunExpert.Logger
{
    public static class LogHelper
    {
        private static LogBase logger = null;
        public static void Log(LogTarget target, Exception ex)
        {
            switch (target)
            {
                case LogTarget.File:
                    logger = new FileLogger();
                    logger.Log(ex);
                    break;
                case LogTarget.Database:
                    logger = new DBLogger();
                    logger.Log(ex);
                    break;
                default:
                    return;
            }
        }
    }
}
