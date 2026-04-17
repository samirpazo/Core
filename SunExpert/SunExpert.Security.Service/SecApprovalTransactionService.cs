using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.AspNet.SignalR.Client;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.Security.RepositoryInterface;

namespace SunExpert.Security.Service
{
    public partial class SecurityService
    {

        public SecApprovalTransaction SecApprovalTransactionInsert(SecApprovalTransaction ats, int usrCreate)
        {
            ats.UsrCreateID = usrCreate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Add<SecApprovalTransaction>(ats);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return ats;
        }
        public SecApprovalTransaction SecApprovalTransactionUpdate(SecApprovalTransaction ats, int usrUpdate)
        {
            ats.UsrUpdateID = usrUpdate;

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    uow.Attach<SecApprovalTransaction>(ats);
                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

            return ats;
        }
        public SecAlertCE SecApprovalTransactionApproved(SecApprovalTransactionCE ats)
        {

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    SecAlertCE trs = uow.SecurityRepository.SecApprovalTransactionApproved(ats);
                    if (trs.PstID == 0)
                    {
                        var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                        var hub = connection.CreateHubProxy("notification");
                        connection.Start().Wait();
                        hub.Invoke("SendMessageGroup", new
                        {
                            Name = trs.AleName,
                            Body = "Documento: " + trs.DocumentNumber,
                            Link = "172.16.1.9:8182"
                        }, trs.UsrCreateID);
                    }
                    else
                    {

                    }
                    return null;
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }

            }

        }
        public List<SecApprovalCircuitCE> SecCircuit_ListByTrigger(SecApprovalTransactionCE ats)
        {

            using (ISecurityUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.SecurityRepository.SecCircuit_ListByTrigger(ats);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }

        }

    }
}
