using System;

namespace SunExpert.Logger
{
    public partial class LogService : ILogService
    {
        private ILogUoW GetUoWInstance()
        {
            return new LogUoW();
        }

        #region Log Errors - Cargar Configuracion
        public LogCE GetRouteFile()
        {
            try
            {
                using (ILogUoW uow = GetUoWInstance())
                {
                    return uow.LogRepository.GetRouteFile();
                }
            }
            catch (Exception ex)
            {

                throw ex.GetBaseException();
            }
        }

        #endregion

        #region Log Errors - Guardar Configuracion
        public void Log_Save(LogCE obj)
        {
            using (ILogUoW uow = GetUoWInstance())
            {
                try
                {

                    uow.LogRepository.Log_Save(obj);

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                // return agf;
            }
        }

        #endregion
    }
}
