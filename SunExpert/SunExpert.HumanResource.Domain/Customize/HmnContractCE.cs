using System;

namespace SunExpert.HumanResource.Domain.Customize
{
    public class HmnContractCE
    {
        public string DNI { get; set; }
        public string TRABAJADOR { get; set; }
        public string POSICION { get; set; }
        public string AREA { get; set; }
        public string CODCENTROCOSTO { get; set; }
        public string CENTROCOSTO { get; set; }
        public string LINEANEGOCIO { get; set; }
        public string TIPOCOSTO { get; set; }
        public string TIPOTRAJADOR { get; set; }
        public string CRITICIDAD { get; set; }
        public int? IDTRABAJADORWkrID { get; set; }
        public int? CONTRACTCtmID { get; set; }
        public int? PERSONNtpID { get; set; }
        public string FNAC { get; set; }
        public string AREID { get; set; }
        // public string FINDECONTRATO { get; set; }
        // public string TIPOCONTRATO { get; set; }
        public int? CONTRACTPstID { get; set; }
        public string PemEmail { get; set; }
        public string PpnNumberPhone { get; set; }
        public string PadAddress { get; set; }
        public string DisProDep { get; set; }
        public string HmnEstado { get; set; }
        public DateTime DateBegin { get; set; }
        public DateTime DateEnd { get; set; }
        public byte? SecStatus { get; set; }
        public int? CtrStatus { get; set; }
        public int? TypeWorker { get; set; }
    }
}
