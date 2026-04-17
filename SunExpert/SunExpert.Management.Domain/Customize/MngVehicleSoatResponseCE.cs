using Newtonsoft.Json;
using System;
using System.Globalization;

namespace SunExpert.Management.Domain.Customize
{
    public class MngVehicleSoatResponseCE
    {

        public string NombreCompania { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string Placa { get; set; }
        public string NumeroPoliza { get; set; } //000000000201130122500100
        public string NombreUsoVehiculo { get; set; }
        public string NombreClaseVehiculo { get; set; }
        public string Estado { get; set; }
        public string CodigoUnicoPoliza { get; set; } //0440000000002011301225001002
        public string CodigoSBSAseguradora { get; set; } //044
        public DateTime? FechaControlPolicial { get; set; }
        public string NombreContratante { get; set; }
        public string NombreUbigeo { get; set; }
        public string NumeroSerieMotor { get; set; }
        public string NumeroSerieChasis { get; set; }
        public string NumeroAseguradora { get; set; }
        public string TipoCertificado { get; set; }
        public DateTime? FechaCreacion { get; set; }

    }
}
