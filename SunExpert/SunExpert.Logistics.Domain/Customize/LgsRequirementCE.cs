
using System;
using System.Collections.Generic;
using SunExpert.Security.Domain;

namespace SunExpert.Logistics.Domain
{
    public class LgsRequirementCE
    {
        public int? ReqID { get; set; }
        public string ReqDocumentNumber { get; set; }
        public byte? TypeRequirement { get; set; }

        public string TypeRequirementName { get; set; }
        public DateTime? ReqDate { get; set; }
        public int? CmpID { get; set; }
        public int? UsrID { get; set; }
        public int? AreID { get; set; }
        public DateTime? ReqAuthorizationDate { get; set; }
        public DateTime? ReqCancelDate { get; set; }
        public DateTime? ReqAttentionDate { get; set; }
        public int? DocNumInput { get; set; }
        public int? DocNumOutput { get; set; }
        public DateTime? DateInput { get; set; }
        public DateTime? DateOutput { get; set; }
        public byte? ReqCommitted { get; set; }
        public string ReqObservation { get; set; }
        public byte? ReqStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? ReqOrderNum { get; set; }
        public string AccountingAccount { get; set; }
        public string CreationDate { get; set; }



        public string RqStatusName { get; set; }
        public string CmpName { get; set; }
        public string UsrName { get; set; }
        public string AreName { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }

        public virtual List<LgsRequirementDetailCE> Detail { get; set; }

        //datos adicionales
        public string RequestDispatchedSAP { get; set; }
        public string RequestRegisteredSAP { get; set; }
        public string RequestCollectedSAP { get; set; }
        public string RequestComments { get; set; }
        public string RequestAccount { get; set; }
        public string PatchFile { get; set; }
        public string ReqDocumentPath { get; set; }
        public string DocNumRequeriment { get; set; }
        public int ItmsGrpCod { get; set; }
        public DateTime? OrderDate { get; set; }
        public string OrderStatus { get; set; }
        public int? NtpDispatchedID { get; set; }
        public int? NtpCollectedID { get; set; }
        public virtual SecApprovalTransactionCE Transaction { get; set; }

        //APPROVAL TRANSACTION
        public int AtsID { get; set; }
        public int PstID { get; set; }
        public int AccID { get; set; }
        public int UsrIDTrigger { get; set; }


        //para validar su pedido con stock
        public int? CceID { get; set; }
        public int? BslID { get; set; }
        public string ArtCode { get; set; }
        public int? DerID { get; set; }
    }
}
