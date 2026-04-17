using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.QueryManager.Domain.Customize;

namespace SunExpert.QueryManager.Repository
{
    public partial class QueryManagerContext
    {

        #region Paginacion
        public DataTableAdapter QryConfiguration_P(DataTableRequest dt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this,
                    "QryConfiguration_P"
                    , SqlHelper.SqlParameter("Length", dt.length)
                    , SqlHelper.SqlParameter("Start", dt.start)
                    , SqlHelper.SqlParameter("Column", dt.orderColumn)
                    , SqlHelper.SqlParameter("Dir", dt.orderDir)
                    , SqlHelper.SqlParameter("Search", dt.searchText)
                );


            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();

            reader.NextResult();

            List<QryConfigurationCE> list = ObjContext.Translate<QryConfigurationCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;

        }
        #endregion


        #region Listar por modulo
        public List<QryConfigurationCE> QryConfiguration_L(QryConfigurationCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "QryConfiguration_L"
                    , SqlHelper.SqlParameter("Search", obj.Search)
                    , SqlHelper.SqlParameter("OptID", obj.OptID)
                    , SqlHelper.SqlParameter("UsrID", obj.UsrID)
                );

            return ObjContext.Translate<QryConfigurationCE>(reader).ToList();
        }
        #endregion


        #region Metodo General
        public DataTable QryGeneral(QryConfigurationCE obj)
        {
            try
            {
                SqlParameter[] parameters;
                string[] paramValue;
                string[] param;

                if (obj.QryParamsArray == null) { throw new Exception("Error, no se han configurado Criterios de Busqueda"); }
                if (obj.QryParamsArrayValue == null) { throw new Exception("Error, No se han cargado los Valores de busqueda"); }

                //paramValue = obj.QryParamsArrayValue.Split(',');

                // ------------------------------------------------------------------------------
                string[] parts = Regex.Split(obj.QryParamsArrayValue, ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");

                for (int i = 0; i < parts.Length; i++)
                {
                    parts[i] = parts[i].Trim();
                    if (parts[i].StartsWith("\"") && parts[i].EndsWith("\""))
                    {
                        parts[i] = parts[i].Substring(1, parts[i].Length - 2).Replace("'", "");
                    }
                }

                // Crear un arreglo de cadenas con los valores formateados
                paramValue = new string[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                {
                    paramValue[i] = parts[i];
                }
                // ------------------------------------------------------------------------------

                param = obj.QryParamsArray.Split(',');

                parameters = new SqlParameter[param.Length];

                for (int i = 0; i < param.Length; i++)
                {
                    //&& paramValue[i].Trim() != ""
                    if (param[i].Trim() != "")
                    {
                        parameters[i] = new SqlParameter(param[i].Trim(), paramValue[i].Trim() == null ? "" : paramValue[i].Trim());
                    }
                }

                DataTable list = new DataTable();

                if (parameters[0] == null)
                {
                    var reader = SqlHelper.ExecuteDataReader(
                        this
                        , obj.QryNameProcedure
                    );

                    list.Load(reader);
                }
                else
                {
                    var reader = SqlHelper.ExecuteDataReader(
                        this
                        , obj.QryNameProcedure
                        , parameters
                    );

                    list.Load(reader);
                }


                return list;
            }
            catch (Exception ex)
            {

                throw ex;
            }


        }
        #endregion


        //#region EXECUTE SQL
        //public DataTable QryExecuteSQL(QryTransactSQL obj)
        //{
        //    try
        //    {

        //        DataTable list = new DataTable();
        //        var reader = SqlHelper.ExecuteReaderTransactSQL(
        //                this
        //                , obj.TransactSQL
        //            );


        //        list.Load(reader);

        //        return list;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }


        //}
        //#endregion

        public QryTokenCE QryPaginationToken_L(int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "QryPaginationToken_L"
                    , SqlHelper.SqlParameter("UsrID", requestID)
                );

            return ObjContext
            .Translate<QryTokenCE>(reader)
            .FirstOrDefault();
        }
        public QryTokenCE QryPaginationToken_V(Guid? Token)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "QryPaginationToken_V"
                    , SqlHelper.SqlParameter("Token", Token)
                );

            return ObjContext
            .Translate<QryTokenCE>(reader)
            .FirstOrDefault();
        }
        public QryTokenCE QryCreatedToken_I(int requestID)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "QryCreatedToken_I"
                    , SqlHelper.SqlParameter("UsrID", requestID)
                );

            return ObjContext
            .Translate<QryTokenCE>(reader)
            .FirstOrDefault();
        }

    }
}
