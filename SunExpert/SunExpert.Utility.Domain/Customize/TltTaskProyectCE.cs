using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.Utility.Domain.Customize
{
    public class TltTaskProyectCE
    {
        public int? TkpID { get; set; }
        public int? PrjID { get; set; }
        public int? StrID { get; set; }
        public string TkpTitle { get; set; }
        public string TkpDescription { get; set; }
        public int? PrsID { get; set; }
        public int? UsrID { get; set; }
        public int? AreID { get; set; }
        public string AreName { get; set; }
        public byte? TkpStatus { get; set; }
        public DateTime? TkpDateTraslate { get; set; }
        public int? PrsIDTraslate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string TkpStatusName { get; set; }
        public string TkpStatusColor { get; set; }
        public string WorkerName { get; set; }
        public DateTime? TkpDateBegin { get; set; }
        public string TkpDateBeginName { get; set; }
        public DateTime? TkpDateEnd { get; set; }
        public string TkpDateEndName { get; set; }
        public int? xTipoProcess { get; set; }
        public string TkpReasonTraslate { get; set; }
        public byte? TkpPaused { get; set; }
        public byte? TkpPriority { get; set; }
        public DateTime? TkpDate { get; set; }
        public string TkpDateName { get; set; }

        //tickets por mes dashboard
        public int? TicketsByMonth { get; set; }
        public int? TicketsOpen { get; set; }

        //tickets por responsable
        public int? TkpQuantity { get; set; }
        public string TkpResponsible { get; set; }

        //tickets de los ultimos meses
        public string TkpMonthName { get; set; }
    }
}
