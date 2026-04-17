using System;
using System.Collections.Generic;
using Sunexpert.FreshProduction.Domain.Customize;
using Sunexpert.FreshProduction.Domain.Entity;
using Sunexpert.FreshProduction.RepositoryInterface.UoW;
using SunExpert.Helper.Plugin;

namespace SunExpert.FreshProduction.Service
{
    public partial class FreshProductionService
    {
        public DataTableAdapter TasMaterialReception_p(DataTableRequest dr)
        {
            DataTableAdapter list = new DataTableAdapter();

            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    list = uow.FreshProductionRepository.TasMaterialReception_P(dr);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            return list;
        }
        public List<PrfMaterialReceptionCE> PrfMaterialReception_ListByCreateLotProduction(PrfMaterialReceptionCE obj)
        {


            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    return uow.FreshProductionRepository.PrfMaterialReception_ListByCreateLotProduction(obj);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }
        public PrfMaterialReception PrfMaterialReception_save(PrfMaterialReception obj)
        {
            PrfMaterialReception mrs = new PrfMaterialReception();
            using (IFreshProductionUoW uow = GetUoWInstance())
            {
                try
                {
                    //uow.BeginTransaction();
                    if (obj.MarID != 0)

                        uow.FreshProductionRepository.Attach<PrfMaterialReception>(obj);

                    else uow.FreshProductionRepository.Add<PrfMaterialReception>(obj);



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
