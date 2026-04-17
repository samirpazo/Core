using Microsoft.AspNet.SignalR.Client;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;
using SunExpert.Logger;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter PrfCreateLayette_p(DataTableRequest dtr)
        {
            try
            {
                DataTableAdapter da = new DataTableAdapter();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    da = uow.FreshProductionRepository.PrfCreateLayette_P(dtr);
                }
                return da;
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }

        public PrfCreateLayette PrfCreateLayette_S(PrfCreateLayette obj)
        {
            PrfCreateLayette lay = new PrfCreateLayette();
            foreach (var fecha in obj.SecUpdate.ToString())
            {
                obj.CreateLayetteDetail[0].SecCreate = DateTime.Now;
                obj.CreateLayetteDetail[0].SecUpdate = DateTime.Now;
            }

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    if (obj.LayID != 0)
                    {
                        uow.FreshProductionRepository.Attach<PrfCreateLayette>(obj);
                    }
                    else
                    {
                        uow.FreshProductionRepository.Add<PrfCreateLayette>(obj);
                    }
                    uow.SaveChangesTransaction();
                    if (obj.LayStatus == 2)//estado terminado
                    {
                        var connection = new HubConnection(ConfigurationManager.AppSettings["ROOT_API"]);
                        var hub = connection.CreateHubProxy("notification");
                        connection.Start().Wait();
                        hub.Invoke("SendMessageGroupHydrothermal",
                            "ghost"
                            );
                    }
                }
                catch (Exception ex)
                {
                    //LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
                return lay;
            }
        }
        public List<PrfCreateLayetteCE> PrfLayette_L()
        {

            List<PrfCreateLayetteCE> list = new List<PrfCreateLayetteCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfLayette_L();
                    return list;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }
        public List<PrfCreateLayetteDetailCE> ListPalett(int LayID)
        {
            try
            {
                List<PrfCreateLayetteDetailCE> list = new List<PrfCreateLayetteDetailCE>();
                using (IFreshProductionUoW uow = GetUoWInstance())
                {
                    list = uow.FreshProductionRepository.ListPalett(LayID);
                    return list;
                }
            }
            catch (Exception ex)
            {
                LogHelper.Log(LogTarget.File, ex);
                throw ex.GetBaseException();
            }
        }


        public List<PrfRowColumnCoolingCE> PrfLayette_getRowColumnCooling()
        {
            List<PrfRowColumnCoolingCE> dta = new List<PrfRowColumnCoolingCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    dta = uow.FreshProductionRepository.PrfLayette_getRowColumnCooling();
                    return dta;
                }
                catch (Exception ex)
                {
                    LogHelper.Log(LogTarget.File, ex);
                    throw ex.GetBaseException();
                }
            }
        }


    }
}
