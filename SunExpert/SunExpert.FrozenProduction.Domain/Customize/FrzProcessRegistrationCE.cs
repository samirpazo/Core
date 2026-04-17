using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProcessRegistrationCE
    {
        public int FprID { get; set; }
        public int PprID { get; set; }
        public DateTime? FprDate { get; set; }
        public byte? FprTypeProcess { get; set; }
        public string TypeProcessName { get; set; }
        public TimeSpan? FprHourBegin { get; set; }
        public TimeSpan? FprHourEnd { get; set; }
        public string FprYuliano { get; set; }
        public decimal? FprMovedRawMaterial { get; set; }  // materia prima movida 
        public decimal? FprMovedRawMaterialAcu { get; set; } // materia prima movida acumulada
        public decimal? FprProcessRawMaterial { get; set; } // materia prima procesada
        public decimal? FprProcessRawMaterialAcu { get; set; } // materia prima procesada acumulada
        public int? TrnID { get; set; } // id del turno
        public byte? FprStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? UsrCreateID { get; set; }

        //Datos para filtrar 
        public DateTime? BeginDate { get; set; }
        public DateTime? endDate { get; set; }
        public virtual List<FrzProcessRegistrationDetailCE> DataProcessRegistrationDetail { get; set; }
        public virtual List<FrzDiscardReceptionProcessCE> DataDiscardReceptionProcess { get; set; }
    }
}
