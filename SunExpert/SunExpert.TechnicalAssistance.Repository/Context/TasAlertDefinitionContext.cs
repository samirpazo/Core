using SunExpert.Framework.Sql;
using SunExpert.General.Domain.Customize;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;
using SunExpert.TechnicalAssistance.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain.Entity;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.TechnicalAssistance.Repository
{
    public partial class TechnicalAssistanceContext
    {
        public DataTableAdapter TasAlertDefinition_P(DataTableRequest dt)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this,
                "TasAlertDefinition_P"
               , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
            ))
            {
                int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
                reader.NextResult();

                List<TasAlertDefinitionCE> list = ObjContext.Translate<TasAlertDefinitionCE>(reader).ToList();
                return new DataTableAdapter(dt.draw, list, rt);
            }
        }

        public TasAlertDefinition TasAlertDefinition_Get(int aldId)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this,
                "TasAlertDefinition_Get",
                SqlHelper.SqlParameter("AldID", aldId)
            ))
            {
                return ObjContext.Translate<TasAlertDefinition>(reader).FirstOrDefault();
            }
        }

        public List<GenObjectAliasCE> TasAlertDefinition_Tables(string search)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this,
                "TasAlertDefinition_Tables",
                SqlHelper.SqlParameter("Search", search ?? string.Empty)
            ))
            {
                return ObjContext.Translate<GenObjectAliasCE>(reader).ToList();
            }
        }

        public List<GenObjectAliasCE> TasAlertDefinition_Columns(string tableName)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this,
                "TasAlertDefinition_Columns",
                SqlHelper.SqlParameter("TableName", tableName)
            ))
            {
                return ObjContext.Translate<GenObjectAliasCE>(reader).ToList();
            }
        }

        // Métodos para consultar aliases
        public GenObjectAlias TasAlertDefinition_GetAliasByName(string alsAlias, byte typeObject)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this,
                "TasAlertDefinition_GetAliasByName",
                SqlHelper.SqlParameter("AlsAlias", alsAlias),
                SqlHelper.SqlParameter("TypeObject", typeObject)
            ))
            {
                return ObjContext.Translate<GenObjectAlias>(reader).FirstOrDefault();
            }
        }

        public List<GenObjectAlias> TasAlertDefinition_GetAllColumnAliases()
        {
            using (var reader = SqlHelper.ExecuteDataReader(this, "TasAlertDefinition_GetAllColumnAliases"))
            {
                return ObjContext.Translate<GenObjectAlias>(reader).ToList();
            }
        }

        public List<GenObjectAlias> TasAlertDefinition_GetAliasesByTable(string tableName)
        {
            using (var reader = SqlHelper.ExecuteDataReader(this,
                "TasAlertDefinition_GetAliasesByTable",
                SqlHelper.SqlParameter("TableName", tableName)
            ))
            {
                return ObjContext.Translate<GenObjectAlias>(reader).ToList();
            }
        }
    }
}
