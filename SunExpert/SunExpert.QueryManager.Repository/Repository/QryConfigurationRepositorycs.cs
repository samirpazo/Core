using SunExpert.Helper.Plugin;
using SunExpert.QueryManager.Domain.Customize;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Security;
using System.Text.RegularExpressions;

namespace SunExpert.QueryManager.Repository
{
    public partial class QueryManagerRepository
    {

        public DataTableAdapter QryConfiguration_P(DataTableRequest dt)
        {
            return _DbContext.QryConfiguration_P(dt);
        }


        #region Listar por modulo
        public List<QryConfigurationCE> QryConfiguration_L(QryConfigurationCE obj)
        {
            return _DbContext.QryConfiguration_L(obj);
        }
        #endregion


        #region Metodo General
        public DataTable QryGeneral(QryConfigurationCE obj)
        {
            return _DbContext.QryGeneral(obj);

        }
        #endregion

        #region Execute SQL
        public DataTable QryExecuteSQL(QryTransactSQL obj)
        {
            //return _DbContext.QryExecuteSQL(obj);

            try
            {
                DataTable list = new DataTable();
                string Consulta = obj.TransactSQL;

                if (Consulta.Contains("UPDATE") || Consulta.Contains("INSERT") || Consulta.Contains("DELETE") || Consulta.Contains("ALTER") || Consulta.Contains("DROP") || Consulta.Contains("CREATE"))
                {
                    throw new Exception("Error, No ´puede realizar dicha Operación");
                }


                DbDataReader dr;
                var cn = _DbContext.Database.Connection;

                if (_DbContext.Database.Connection.State != ConnectionState.Open)
                    cn.Open();
                using (var cmd = cn.CreateCommand())
                {
                    cmd.CommandType = CommandType.Text;

                    cmd.CommandText = Consulta;
                    dr = cmd.ExecuteReader();
                }

                list.Load(dr);


                return list;
            }
            catch (Exception e)
            {
                throw e.GetBaseException();
            }

        }
        #endregion

        public QryTokenCE QryPaginationToken_L(int requestID)
        {
            return _DbContext.QryPaginationToken_L(requestID);
        }
        public QryTokenCE QryPaginationToken_V(Guid? Token)
        {
            return _DbContext.QryPaginationToken_V(Token);
        }
        public QryTokenCE QryCreatedToken_I(int requestID)
        {
            return _DbContext.QryCreatedToken_I(requestID);
        }

        public DataTable ExecuteStoredProcedureSafely(QryTransactSQL obj)
        {
            if (obj == null || string.IsNullOrWhiteSpace(obj.TransactSQL))
                throw new SecurityException("TransactSQL is required");

            var consulta = obj.TransactSQL.Trim();

            // 🔐 Solo permite: EXEC SP @param=value, @param2='value'
            var regex =
                @"^EXEC\s+\[?[A-Za-z0-9_]+\]?" +
                @"(?:\s+@[A-Za-z0-9_]+\s*=\s*'?[A-Za-z0-9_]+'?" +
                @"(?:\s*,\s*@[A-Za-z0-9_]+\s*=\s*'?[A-Za-z0-9_]+'?)*)?$";

            if (!Regex.IsMatch(consulta, regex, RegexOptions.IgnoreCase))
                throw new SecurityException("Only EXEC Stored Procedures with @named parameters are allowed");
             
            var execBody = consulta.Substring(4).Trim();
             
            var parts = execBody.Split(new[] { ' ' }, 2);

            var spName = parts[0]
                .Replace("[", "")
                .Replace("]", "")
                .Trim();

            var paramString = parts.Length > 1 ? parts[1] : null;

            var table = new DataTable();
            var cn = (SqlConnection)_DbContext.Database.Connection;

            if (cn.State != ConnectionState.Open)
                cn.Open();

            using (var cmd = new SqlCommand(spName, cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                 
                if (!string.IsNullOrEmpty(paramString))
                {
                    var parameters = paramString.Split(',');

                    foreach (var p in parameters)
                    {
                        var kv = p.Split('=');

                        if (kv.Length != 2)
                            throw new SecurityException("Invalid parameter format");

                        var name = kv[0].Trim();

                        if (!name.StartsWith("@"))
                            throw new SecurityException("Parameters must start with @");

                        var rawValue = kv[1].Trim().Trim('\'');

                        SqlParameter param;

                        if (int.TryParse(rawValue, out int intVal))
                        {
                            param = new SqlParameter(name, SqlDbType.Int)
                            {
                                Value = intVal
                            };
                        }
                        else if (DateTime.TryParse(rawValue, out DateTime dateVal))
                        {
                            param = new SqlParameter(name, SqlDbType.DateTime)
                            {
                                Value = dateVal
                            };
                        }
                        else
                        {
                            param = new SqlParameter(name, SqlDbType.VarChar)
                            {
                                Value = rawValue
                            };
                        }

                        cmd.Parameters.Add(param);
                    }
                }

                using (var dr = cmd.ExecuteReader())
                {
                    table.Load(dr);
                }
            }

            return table;
        }
    }
}
