using SAPbobsCOM;
using SunExpert.Logger;
using SunExpert.Logistics.Domain;
using SunExpert.Logistics.Domain.Entity;
using SunExpert.Logistics.RepositoryInterface.UoW;
using SunExpert.Security.Domain;

namespace SunExpert.SAPService.Services
{
    public class SAPOutboundService
    {
        private readonly SAPServices _sapService;
        private readonly ILogisticsUoW _uow;

        public SAPOutboundService(SAPServices sapService, ILogisticsUoW uow)
        {
            _sapService = sapService;
            _uow = uow;
        }

        public int LgsRequirement_VerifyWareExit(LgsRequirementCE obj)
        {
            try
            {
                int r = _uow.LogisticsRepository.LgsRequirement_VerifyWareExit(obj);
                return r;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw;
            }
        }

        public bool ProcessSAPOutbound(LgsRequirementCE obj, SecUserSAPCE userSAP)
        {
            SAPbobsCOM.Company company = null; // Declarar antes del try
            try
            {
                 
                _uow.BeginTransaction();

                int itsCharge = this.LgsRequirement_VerifyWareExit(obj);
                if (itsCharge > 0)
                {
                    throw new Exception("El requerimiento ya está cargado");
                }

                // Conexión a SAP usando _sapService
                company = _sapService.ConnectToSAP(userSAP.UssUserCode, userSAP.UssPassword);
                company.StartTransaction();

                int lRetCode;
                string sErrMsg;
                int lErrCode;

                var oSalidaMercanciaSAP = (SAPbobsCOM.Documents)company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit);

                obj.ReqDate = DateTime.Now;
                oSalidaMercanciaSAP.TaxDate = obj.ReqDate.Value;
                oSalidaMercanciaSAP.DocDate = obj.ReqDate.Value;
                oSalidaMercanciaSAP.Reference2 = obj.ReqID.ToString();

                LgsInventoryExit exit = new LgsInventoryExit
                {
                    IexCommentary = obj.RequestComments,
                    IexDate = obj.ReqDate.Value,
                    IexGloss = obj.RequestAccount,
                    Details = new List<LgsInventoryExitDetail>()
                };

                foreach (var objtemp in obj.Detail)
                {
                    var det = new LgsInventoryExitDetail
                    {
                        ArtCode = objtemp.ArtCode,
                        BslID = objtemp.BslID,
                        CceID = objtemp.CceID,
                        ComID = objtemp.ComID,
                        DerDocumentNumber = obj.ReqDocumentNumber,
                        DerNumLine = (int)objtemp.DerNumLine,
                        IedDescription = objtemp.DerDescription,
                        IedQuantity = objtemp.DerQuantityServed,
                        PrjCode = objtemp.PrjCode,
                        TypeCost = objtemp.TypeCost,
                        TypeMaintenance = objtemp.TypeMaintenance,
                        WhsID = 1,
                        SitID = objtemp.SitID,
                        SisID = objtemp.SisID
                    };

                    exit.Details.Add(det);
                    oSalidaMercanciaSAP.Lines.ItemCode = objtemp.ArtCode;
                    oSalidaMercanciaSAP.Lines.WarehouseCode = "01";
                    oSalidaMercanciaSAP.Lines.Quantity = (double)objtemp.DerQuantityServed;
                    oSalidaMercanciaSAP.Lines.CostingCode = objtemp.CceID.ToString();
                    oSalidaMercanciaSAP.Lines.CostingCode2 = objtemp.BslID.ToString();
                    oSalidaMercanciaSAP.Lines.CostingCode3 = objtemp.TypeCostName;
                    oSalidaMercanciaSAP.Lines.ProjectCode = objtemp.PrjCode;
                    oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_SUN_NOMPROY").Value = objtemp.PrjName;
                    oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_SYP_REQUERIMIENTO").Value = obj.ReqDocumentNumber;
                    oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_SUN_REQLINEA").Value = objtemp.DerNumLine.ToString();
                    oSalidaMercanciaSAP.Lines.UserFields.Fields.Item("U_SUN_REQID").Value = obj.ReqID.ToString() ?? "";

                    oSalidaMercanciaSAP.Lines.Add();
                }

                oSalidaMercanciaSAP.Comments = obj.RequestRegisteredSAP;
                oSalidaMercanciaSAP.JournalMemo = obj.RequestAccount;
                oSalidaMercanciaSAP.UserFields.Fields.Item("U_SYP_RECOGIDO").Value = obj.RequestCollectedSAP;
                oSalidaMercanciaSAP.UserFields.Fields.Item("U_SYP_AUTORIZADO").Value = obj.RequestDispatchedSAP;
                oSalidaMercanciaSAP.UserFields.Fields.Item("U_SYP_COMENTARIOS").Value = obj.RequestComments;
                oSalidaMercanciaSAP.UserFields.Fields.Item("U_SUN_REQID").Value = obj.ReqID.ToString() ?? "";

                lRetCode = oSalidaMercanciaSAP.Add();

                if (lRetCode != 0)
                {
                    company.GetLastError(out lErrCode, out sErrMsg);
                    throw new Exception(sErrMsg);
                }
                else
                {
                    int OutSalidaMercanciaSAP = Convert.ToInt32(company.GetNewObjectKey());
                    exit.IexCodeExternal = OutSalidaMercanciaSAP.ToString();
                    exit.NtpDispatchedID = (int)obj.NtpDispatchedID;
                    exit.NtpCollectedID = (int)obj.NtpCollectedID;
                    _uow.LogisticsRepository.Add(exit);
                    _uow.SaveChanges();
                }

                company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_Commit);
                _sapService.Disconnect();
                _uow.Commit();

                company = null;
                return true;
            }
            catch (Exception ex)
            {
                if (company != null && company.Connected)
                {
                    company.EndTransaction(SAPbobsCOM.BoWfTransOpt.wf_RollBack);
                    _sapService.Disconnect();
                }

                _uow.Rollback();
                throw new Exception($"Error en la integración con SAP: {ex.Message}");
            }

        }
    }
}
