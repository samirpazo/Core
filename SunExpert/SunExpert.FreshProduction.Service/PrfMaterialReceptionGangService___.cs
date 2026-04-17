using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public List<prfMaterialReceptionGangCE> prfMaterialReceptionGang_search(int RcsID)
        {
            List<prfMaterialReceptionGangCE> list = new List<prfMaterialReceptionGangCE>();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.prfMaterialReceptionGang_search(RcsID);
                    return list;
                }
                catch (Exception ex)
                {

                    throw ex.GetBaseException();
                }
            }
        }


        public PrfMaterialReceptionGang PrfMaterialReceptionGang_save(PrfMaterialReceptionGang obj)
        {
            PrfMaterialReceptionGang mrs = new PrfMaterialReceptionGang();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.MrgID != 0)

                        uow.FreshProductionRepository.Attach<PrfMaterialReceptionGang>(obj);

                    else uow.FreshProductionRepository.Add<PrfMaterialReceptionGang>(obj);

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
