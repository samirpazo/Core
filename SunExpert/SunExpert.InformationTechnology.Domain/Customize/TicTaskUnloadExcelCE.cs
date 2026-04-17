using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.InformationTechnology.Domain.Customize
{
    public class TicTaskUnloadExcelCE
    {
        public string NOMBRE_PROYECTO { get; set; }
        public string AREA { get; set; }
        public int? ID_TAREA { get; set; }
        public string TITULO { get; set; }
        public string DESCRIPCION { get; set; }
        public DateTime? FECHA_INICIO { get; set; }
        public DateTime? FECHA_FIN { get; set; }
        public string TIEMPO_EMPLEADO { get; set; }
        public string NOMBRE_TRABAJADOR { get; set; }
        public string CARGO_TRABAJADOR { get; set; }
        public string TIPO_PROYECTO { get; set; }
        public string PRIORIDAD { get; set; }
        public string CRITICIDAD { get; set; }
        public string ESTADO { get; set; }
        public string AREA_ATENDIDA { get; set; }
        public string USUARIO_ATENDIDO { get; set; }
        public Decimal? PUNTOS_DE_HISTORIA { get; set; }

    }
}
