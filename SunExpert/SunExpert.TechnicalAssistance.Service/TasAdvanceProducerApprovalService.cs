using Microsoft.AspNet.SignalR.Client;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpert.Security.Domain.Customize;
using SunExpert.TechnicalAssistance.Domain;
using SunExpert.TechnicalAssistance.RepositoryInterface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.TechnicalAssistance.Service
{
    public partial class TechnicalAssistanceService
    {
        public DataTableAdapter TasAdvanceProducerApproval_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasAdvanceProducerApproval_P(dtr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
            return list;
        }

        public TasAdvanceProducerCE TasAdvanceProducerApproval_ByID(TasAdvanceProducerCE dtr)
        {
            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.TechnicalAssistanceRepository.TasAdvanceProducerApproval_ByID(dtr);
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }

        public SecAlertCE TasAdvanceProducerApproval_SMasive(SecApprovalTransactionCE ats)
        {

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    SecAlertCE trs = uow.TechnicalAssistanceRepository.TasApprovalTransactionApproved(ats);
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

        public DataTableAdapter TasApprovalTransactionListStatus_P(DataTableRequest dtr)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (ITechnicalAssistanceUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.TechnicalAssistanceRepository.TasApprovalTransactionListStatus_P(dtr);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

    }
}
