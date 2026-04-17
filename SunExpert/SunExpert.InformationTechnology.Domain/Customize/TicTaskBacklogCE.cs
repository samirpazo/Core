using System.Collections.Generic;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicTaskBacklogCE
    {
        public int? TskID { get; set; }
        public int? TkpID { get; set; }
        public int? TspID { get; set; }
        public int? TskParentID { get; set; }
        public string TskTitle { get; set; }
        public string TskDescription { get; set; }
        public decimal? TskStoryPoints { get; set; }

        // Estado de la tarea
        public byte? TskStatus { get; set; }
        public string TskStatusName { get; set; }
        public string TskStatusColor { get; set; }

        // Prioridad de la tarea
        public byte? TskPriority { get; set; }
        public string TskPriorityName { get; set; }
        public string TskPriorityColor { get; set; }

        // Tipo de tarea
        public byte? TypeTask { get; set; }
        public string NameTypeTask { get; set; }

        // Criticidad (TypeLabel)
        public byte? TypeLabel { get; set; }
        public string TskCriticalityName { get; set; }
        public string TskCriticalityColor { get; set; }

        // Asignación
        public string WorkerName { get; set; }

        // Relación padre-hijo (subtareas)
        public int? SubtaskCount { get; set; }
        public int? SubtaskCompletedCount { get; set; }
        public string ItemsDetail { get; set; }
        public List<TicTaskBacklogCE> Children { get; set; } = new List<TicTaskBacklogCE>();
    }

}
