using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.AspNet.SignalR.Client;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {

        public void PrfCountingBoxesPresentation_S(PrfCountingBoxesPresentation CbpCode, int requestID)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (CbpCode.CbpID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfCountingBoxesPresentation>(CbpCode);
                    }
                    else
                    {
                        // uow.FreshProductionRepository.Add<PrfCountingBoxesPresentation>(obj);
                        uow.FreshProductionRepository.PrfCountingBoxesPresentation_S(CbpCode);
                    }

                    /*if (CbpCode != "")
                    {
                        PrfCountingBoxesPresentation cbp = new PrfCountingBoxesPresentation();
                        cbp.CbpID = 0;
                        cbp.CbpCode = CbpCode;
                        cbp.SecStatus = 1;
                        cbp.UsrCreateID = requestID;*/



                    // }
                    uow.SaveChangesTransaction();

                    var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                    var hub = connection.CreateHubProxy("notification");
                    connection.Start().Wait();
                    hub.Invoke("SendMessageTagCountPacking",
                        "updateCountPacking"
                        );

                }
                catch (Exception ex)
                {

                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


        public List<PrfCountingBoxesPresentationCE> PrfCountingBoxesPresentation_PackingBoxes(PrfCountingBoxesPresentationCE obj)
        {
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    List<PrfCountingBoxesPresentationCE> list = new List<PrfCountingBoxesPresentationCE>();
                    list = uow.FreshProductionRepository.PrfCountingBoxesPresentation_PackingBoxes(obj);
                    return list;

                }
                catch (Exception ex)
                {

                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }

        #region Paginacion
        public DataTableAdapter PrfCountingBoxesPresentation_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfCountingBoxesPresentation_P(dr);
                }
                catch (Exception ex)
                {
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }

        public DataTableAdapter PrfCountingBoxesConsolidated_P(DataTableRequest dr)
        {

            DataTableAdapter list = new DataTableAdapter();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfCountingBoxesConsolidated_P(dr);
                }
                catch (Exception ex)
                {
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex;
                }
            }
            return list;
        }
        #endregion

        #region Tranferencia de Conteo de Etiquetas
        public void PrfCountingBoxesPresentation_T(List<PrfCountingBoxesPresentation> list)
        {

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {

                    uow.Attach<PrfCountingBoxesPresentation>(list);
                    uow.SaveChangesTransaction();

                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
            }
        }
        #endregion

    }
}
