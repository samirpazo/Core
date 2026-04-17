namespace SunExpert.Logger
{
    public partial interface ILogService
    {

        #region Log Errors - Cargar Configuracion
        LogCE GetRouteFile();
        #endregion

        #region Log Errors - Guardar Configuracion
        void Log_Save(LogCE obj);
        #endregion
    }
}
