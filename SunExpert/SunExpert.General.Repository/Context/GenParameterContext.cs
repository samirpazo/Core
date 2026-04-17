using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.General.Domain;
using SunExpert.General.Domain.Entity;
using SunExpert.Helper.Plugin;

namespace SunExpert.General.Repository
{
    public partial class GeneralContext
    {
        #region GenParameter
        //public GenParameter GenParameterRecord(GenParameter obj)
        //{
        //    return GenParameter.FirstOrDefault(x => x.PrmID == obj.PrmID);
        //}
        public DataTableAdapter GenParameterByPagination(DataTableRequest dt)
        {
            var filter = dt.GetFilter<GenParameterFilter>();

            var reader = SqlHelper.ExecuteDataReader(this
                , "GenParameterCE_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", dt.searchText)
                , SqlHelper.SqlParameter("UsrID", filter.UsrID)
            );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<GenParameterCE> list = ObjContext.Translate<GenParameterCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }


        public GenParameterCE GenParameter_Search(GenParameterFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(this
                , "GenParameter_Search"
                , SqlHelper.SqlParameter("PrmName", obj.PrmName)
            );

            GenParameterCE prm = ObjContext.Translate<GenParameterCE>(reader).FirstOrDefault();

            return prm;
        }

        #region Obtener paramaetros en lista por nombre
        public List<GenParameterCE> GenParameter_SearchList(string parameters)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenParameter_SearchList"
                    , SqlHelper.SqlParameter("Parameters", parameters)
                );

            List<GenParameterCE> list = ObjContext.Translate<GenParameterCE>(reader).ToList();

            return list;
        }
        #endregion

        public List<GenParameterCE> GenParameter_Listoptions(GenParameterCE obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "GenParameter_Listoptions"
                    , SqlHelper.SqlParameter("Search", obj.Search)
                );

            return ObjContext.Translate<GenParameterCE>(reader).ToList();
        }

        #endregion
    }
}
