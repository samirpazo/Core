using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.InformationTechnology.Domain.Customize;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Listar todos los proyectos
        public List<TicProjectCE> TicProject_List()
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicProject_List"
            );

            var data = ObjContext.Translate<TicProjectCE>(reader).ToList();

            return data;
        }
        #endregion

    }
}
