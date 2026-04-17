using System.Data.Entity;
using System.Linq;
using CodeFirstStoreFunctions;
using SunExpert.Framework.DataContext;
using SunExpert.Framework.Sql;

namespace SunExpert.Logger
{
    public partial class LogContext : ContextDbContext
    {

        #region Constructor
        static LogContext()
        {
            Database.SetInitializer<LogContext>(null);
        }
        internal LogContext() : base() { }
        internal LogContext(string nameOrConnectionString) : base(nameOrConnectionString) { }
        #endregion

        #region Model
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Conventions.Add(new FunctionsConvention<LogContext>("dbo"));
        }
        #endregion

        #region Log Errors - Cargar Configuracion
        public LogCE GetRouteFile()
        {
            var reader = SqlHelper.ExecuteDataReader(this
               , "TicLogErrors_S"
               , SqlHelper.SqlParameter("xFlag", "1")
            );

            LogCE resul = ObjContext.Translate<LogCE>(reader).FirstOrDefault();
            return resul;
        }
        #endregion

        #region Log Errors - Guardar Configuracion

        public void Log_Save(LogCE obj)
        {

            SqlHelper.ExecuteSqlCommand(this
            , "TicLogErrors_U"
            , SqlHelper.SqlParameter("cLogID", obj.LogID)
            , SqlHelper.SqlParameter("cRouteFile", obj.RouteFile)
            , SqlHelper.SqlParameter("cFileName", obj.FileName)
            , SqlHelper.SqlParameter("cException", obj.Exception)
            , SqlHelper.SqlParameter("cCurrentId", obj.CurrentId)
            , SqlHelper.SqlParameter("cNamePc", obj.NamePc)
            , SqlHelper.SqlParameter("cIPLocal", obj.IPLocal)
            , SqlHelper.SqlParameter("cDateHour", obj.DateHour)
        );
        }
        #endregion
    }
}
