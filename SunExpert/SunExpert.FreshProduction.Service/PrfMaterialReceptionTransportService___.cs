using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public List<PrfMaterialReceptionTransportCE> PrfMaterialReceptionTransport_search(int RcsID)
        {
            List<PrfMaterialReceptionTransportCE> list = new List<PrfMaterialReceptionTransportCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.PrfMaterialReceptionTransport_search(RcsID);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
            }
        }


        public PrfMaterialReceptionTransport PrfMaterialReceptionTransport_save(PrfMaterialReceptionTransport obj)
        {
            PrfMaterialReceptionTransport mrs = new PrfMaterialReceptionTransport();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.MrtID != 0)

                        uow.FreshProductionRepository.Attach<PrfMaterialReceptionTransport>(obj);

                    else uow.FreshProductionRepository.Add<PrfMaterialReceptionTransport>(obj);

                    uow.SaveChangesTransaction();
                }
                catch (Exception ex)
                {
                    throw ex.GetBaseException();
                }
                return mrs;
            }
        }
    }
}
