using System.Collections.Generic;
using System.Linq;
using SunExpert.Framework.Sql;
using SunExpert.HelpDesk.Domain.Customize;
using SunExpert.HelpDesk.Domain.Filter;

namespace SunExpert.HelpDesk.Repository
{
    public partial class HelpDeskContext
    {
        #region Listar por estado
        public List<HdkTicketCE> HdkTicket_List(HdkTicketFilter obj)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HdkTicket_List"
                    , SqlHelper.SqlParameter("TypeState", obj.TypeState)
                    , SqlHelper.SqlParameter("PrsID", obj.PrsID)
                );

            List<HdkTicketCE> list = ObjContext.Translate<HdkTicketCE>(reader).ToList();
            return list;
        }
        #endregion

        #region Obtener lista de estados en espera, pendiente, desarrollo y pruebas
        public List<HdkStagesKambaCE> HdkStageKamba_List(HdkTicketFilter fil)
        {
            var reader = SqlHelper.ExecuteDataReader(
                    this
                    , "HdkStageKamba_List"
                );

            List<HdkStagesKambaCE> list = ObjContext.Translate<HdkStagesKambaCE>(reader).ToList();
            foreach (var item in list)
            {
                HdkTicketFilter obj = new HdkTicketFilter();
                obj.TypeState = item.DedValue;
                obj.PrsID = fil.PrsID;
                item.child = this.HdkTicket_List(obj);
            }

            return list;
        }
        #endregion


    }
}
