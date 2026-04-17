using SunExpert.Framework.DataContextInterface;
using SunExpert.Framework.DataRepository;

namespace SunExpert.Logger
{
    public partial class LogRepository : RepositoryDev, ILogRepository
    {
        #region Variables
        protected LogContext _DbContext;
        #endregion

        #region Constructor
        public LogRepository(IContextDbContext context) : base(context)
        {
            _DbContext = (LogContext)context;
        }

        #endregion

        #region Log Errors - Cargar Configuracion
        public LogCE GetRouteFile()
        {
            return _DbContext.GetRouteFile();
        }
        #endregion

        #region Log Errors - Guardar Configuracion
        public void Log_Save(LogCE obj)
        {
            _DbContext.Log_Save(obj);
        }
        #endregion
    }
}
