using SunExpert.Framework.Sql;
using SunExpert.Helper.Plugin;
using SunExpert.InformationTechnology.Domain.Customize;
using SunExpert.InformationTechnology.Domain.Filter;
using System.Collections.Generic;
using System.Linq;

namespace SunExpert.InformationTechnology.Repository
{
    public partial class InformationTechnologyContext
    {

        #region Paginacion
        public DataTableAdapter TicEquipmentAccessory_P(DataTableRequest dt)
        {
            var filter = dt.GetFilter<TicEquipmentAccessoryFilter>();
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentAccessory_P"
                , SqlHelper.SqlParameter("Length", dt.length)
                , SqlHelper.SqlParameter("Start", dt.start)
                , SqlHelper.SqlParameter("Column", dt.orderColumn)
                , SqlHelper.SqlParameter("Dir", dt.orderDir)
                , SqlHelper.SqlParameter("Search", filter.Search)
                , SqlHelper.SqlParameter("EayAccessory", filter.EayAccessory)
                , SqlHelper.SqlParameter("EayOnlyAvailable", filter.EayOnlyAvailable)
                );

            int rt = ObjContext.Translate<int>(reader).FirstOrDefault();
            reader.NextResult();

            List<TicEquipmentAccessoryCE> list = ObjContext.Translate<TicEquipmentAccessoryCE>(reader).ToList();

            DataTableAdapter dta = new DataTableAdapter(dt.draw, list, rt);
            return dta;
        }
        #endregion


        public List<TicEquipmentAccessoryCE> TicEquipmentAccessory_L(TicEquipmentAccessoryFilter flt)
        {
            var reader = SqlHelper.ExecuteDataReader(
                this
                , "TicEquipmentAccessory_P"
                , SqlHelper.SqlParameter("Length", "-1")
                , SqlHelper.SqlParameter("Search", flt.Search)
                , SqlHelper.SqlParameter("EayAccessory", flt.EayAccessory)
                , SqlHelper.SqlParameter("EayOnlyAvailable", 1)
                );

            reader.NextResult();
            List<TicEquipmentAccessoryCE> list = ObjContext.Translate<TicEquipmentAccessoryCE>(reader).ToList();

            return list;
        }


        #region Historial
        public List<TicAccessoryAssignmentHistoryCE> TicEquipmentAccessory_H(TicEquipmentAccessoryFilter flt)
        {
            //var flt = dt.GetFilter<TicEquipmentAccessoryFilter>();
            var reader = SqlHelper.ExecuteDataReader(
               this
               , "TicAccessoryAssignmentHistory_L"
               , SqlHelper.SqlParameter("EayID", flt.EayID)
               , SqlHelper.SqlParameter("CgeID", flt.CgeID)
               , SqlHelper.SqlParameter("OnlyAsigned", flt.OnlyAsigned)
           );

            List<TicAccessoryAssignmentHistoryCE> list = ObjContext.Translate<TicAccessoryAssignmentHistoryCE>(reader).ToList();

            return list;
        }
        #endregion

    }
}