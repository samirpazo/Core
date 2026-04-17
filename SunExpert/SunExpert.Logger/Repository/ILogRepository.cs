using SunExpert.Framework.DataRepositoryInterface;

namespace SunExpert.Logger
{
    public partial interface ILogRepository : IRepositoryDev
    {

        #region Log Errors - Cargar Configuracion
        LogCE GetRouteFile();
        #endregion

        #region Log Errors - Guardar Configuracion
        void Log_Save(LogCE obj);
        #endregion
    }
}
